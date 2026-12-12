using System.Data;
using ExaminationSystem.DAL.Data;
using ExaminationSystem.DAL.Interfaces.Instructor;
using ExaminationSystem.Models.ReadModels;
using Microsoft.Data.SqlClient;

namespace ExaminationSystem.DAL.Repositories.Instructor;

/// <summary>
/// ADO.NET repository for instructor question bank management using existing SQL Server stored procedures.
/// </summary>
public sealed class InstructorQuestionBankRepository : IInstructorQuestionBankRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public InstructorQuestionBankRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    /// <inheritdoc />
    public async Task<QuestionBankQueryResult<CourseQuestionBankDataset>> GetCourseQuestionsAsync(
        int instructorId, int courseId, CancellationToken cancellationToken = default)
    {
        await using var connection = (SqlConnection)await _connectionFactory.CreateConnectionAsync(cancellationToken);

        if (!await InstructorExistsAsync(connection, instructorId, cancellationToken))
        {
            return QuestionBankQueryResult<CourseQuestionBankDataset>.Failure(
                QuestionBankQueryStatus.NotFound, "The specified instructor does not exist.");
        }

        if (!await CourseExistsAsync(connection, courseId, cancellationToken))
        {
            return QuestionBankQueryResult<CourseQuestionBankDataset>.Failure(
                QuestionBankQueryStatus.NotFound, "The specified course does not exist.");
        }

        if (!await IsCourseAssignedAsync(connection, instructorId, courseId, cancellationToken))
        {
            return QuestionBankQueryResult<CourseQuestionBankDataset>.Failure(
                QuestionBankQueryStatus.Forbidden, "This course is not assigned to the specified instructor.");
        }

        var rawQuestions = await GetQuestionsByCourseAsync(connection, courseId, cancellationToken);
        if (rawQuestions.Count == 0)
        {
            return QuestionBankQueryResult<CourseQuestionBankDataset>.Success(new CourseQuestionBankDataset
            {
                CourseID = courseId,
                Questions = []
            });
        }

        var questionIds = rawQuestions.Select(q => q.QuestionID).ToHashSet();
        var choicesByQuestion = await GetChoicesForQuestionsAsync(connection, questionIds, cancellationToken);
        var usedQuestionIds = await GetUsedQuestionIdsAsync(connection, cancellationToken);

        var items = rawQuestions.Select(q => new InstructorCourseQuestionItem
        {
            QuestionID = q.QuestionID,
            QuestionText = q.QuestionText,
            QuestionType = q.QuestionType,
            ModelAnswer = q.ModelAnswer,
            CourseID = q.CourseID,
            IsUsedInExam = usedQuestionIds.Contains(q.QuestionID),
            Choices = choicesByQuestion.GetValueOrDefault(q.QuestionID, [])
        }).ToList();

        return QuestionBankQueryResult<CourseQuestionBankDataset>.Success(new CourseQuestionBankDataset
        {
            CourseID = courseId,
            Questions = items
        });
    }

    /// <inheritdoc />
    public async Task<QuestionBankQueryResult<InstructorCourseQuestionItem>> CreateQuestionAsync(
        int instructorId,
        int courseId,
        string questionText,
        string questionType,
        string modelAnswer,
        IReadOnlyList<(byte ChoiceId, string ChoiceText)> choices,
        CancellationToken cancellationToken = default)
    {
        await using var connection = (SqlConnection)await _connectionFactory.CreateConnectionAsync(cancellationToken);

        if (!await InstructorExistsAsync(connection, instructorId, cancellationToken))
        {
            return QuestionBankQueryResult<InstructorCourseQuestionItem>.Failure(
                QuestionBankQueryStatus.NotFound, "The specified instructor does not exist.");
        }

        if (!await CourseExistsAsync(connection, courseId, cancellationToken))
        {
            return QuestionBankQueryResult<InstructorCourseQuestionItem>.Failure(
                QuestionBankQueryStatus.NotFound, "The specified course does not exist.");
        }

        if (!await IsCourseAssignedAsync(connection, instructorId, courseId, cancellationToken))
        {
            return QuestionBankQueryResult<InstructorCourseQuestionItem>.Failure(
                QuestionBankQueryStatus.Forbidden, "This course is not assigned to the specified instructor.");
        }

        await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync(cancellationToken);
        try
        {
            int newQuestionId;
            await using (var cmd = CreateStoredProcCommand(connection, "dbo.sp_Question_Insert", transaction))
            {
                cmd.Parameters.Add(new SqlParameter("@QuestionText", SqlDbType.NVarChar, 500) { Value = questionText });
                cmd.Parameters.Add(new SqlParameter("@QuestionType", SqlDbType.NVarChar, 10) { Value = questionType });
                cmd.Parameters.Add(new SqlParameter("@ModelAnswer", SqlDbType.NVarChar, 10) { Value = modelAnswer });
                cmd.Parameters.Add(new SqlParameter("@CourseID", SqlDbType.Int) { Value = courseId });
                var outParam = new SqlParameter("@NewQuestionID", SqlDbType.Int) { Direction = ParameterDirection.Output };
                cmd.Parameters.Add(outParam);

                await cmd.ExecuteNonQueryAsync(cancellationToken);
                newQuestionId = Convert.ToInt32(outParam.Value);
            }

            foreach (var (choiceId, choiceText) in choices)
            {
                await using var choiceCmd = CreateStoredProcCommand(connection, "dbo.sp_Choice_Insert", transaction);
                choiceCmd.Parameters.Add(new SqlParameter("@QuestionID", SqlDbType.Int) { Value = newQuestionId });
                choiceCmd.Parameters.Add(new SqlParameter("@ChoiceID", SqlDbType.Int) { Value = (int)choiceId });
                choiceCmd.Parameters.Add(new SqlParameter("@ChoiceText", SqlDbType.NVarChar, 300) { Value = choiceText });
                await choiceCmd.ExecuteNonQueryAsync(cancellationToken);
            }

            await transaction.CommitAsync(cancellationToken);

            return QuestionBankQueryResult<InstructorCourseQuestionItem>.Success(new InstructorCourseQuestionItem
            {
                QuestionID = newQuestionId,
                QuestionText = questionText,
                QuestionType = questionType,
                ModelAnswer = modelAnswer,
                CourseID = courseId,
                IsUsedInExam = false,
                Choices = choices.OrderBy(c => c.ChoiceId).Select(c => new InstructorExamChoiceReview
                {
                    Value = c.ChoiceId.ToString(),
                    Text = c.ChoiceText
                }).ToList()
            });
        }
        catch (SqlException ex) when (IsKnownQuestionOrChoiceSqlError(ex.Number))
        {
            await transaction.RollbackAsync(CancellationToken.None);
            return MapKnownSqlError<InstructorCourseQuestionItem>(ex.Number);
        }
        catch
        {
            await transaction.RollbackAsync(CancellationToken.None);
            throw;
        }
    }

    /// <inheritdoc />
    public async Task<QuestionBankQueryResult<InstructorCourseQuestionItem>> UpdateQuestionAsync(
        int instructorId,
        int questionId,
        string questionText,
        string expectedQuestionType,
        string modelAnswer,
        IReadOnlyList<(byte ChoiceId, string ChoiceText)> choices,
        CancellationToken cancellationToken = default)
    {
        await using var connection = (SqlConnection)await _connectionFactory.CreateConnectionAsync(cancellationToken);

        if (!await InstructorExistsAsync(connection, instructorId, cancellationToken))
        {
            return QuestionBankQueryResult<InstructorCourseQuestionItem>.Failure(
                QuestionBankQueryStatus.NotFound, "The specified instructor does not exist.");
        }

        var existing = await GetQuestionByIdAsync(connection, questionId, cancellationToken);
        if (existing is null)
        {
            return QuestionBankQueryResult<InstructorCourseQuestionItem>.Failure(
                QuestionBankQueryStatus.NotFound, "The specified question does not exist.");
        }

        if (!await IsCourseAssignedAsync(connection, instructorId, existing.CourseID, cancellationToken))
        {
            return QuestionBankQueryResult<InstructorCourseQuestionItem>.Failure(
                QuestionBankQueryStatus.Forbidden, "This question's course is not assigned to the specified instructor.");
        }

        if (!string.Equals(existing.QuestionType, expectedQuestionType, StringComparison.OrdinalIgnoreCase))
        {
            return QuestionBankQueryResult<InstructorCourseQuestionItem>.Failure(
                QuestionBankQueryStatus.InvalidInput, "QuestionType cannot be changed.");
        }

        await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        try
        {
            // Enforce atomically inside the Serializable transaction that questions used in ANY exam cannot be edited.
            var usedQuestionIds = await GetUsedQuestionIdsAsync(connection, cancellationToken, transaction);
            if (usedQuestionIds.Contains(questionId))
            {
                await transaction.RollbackAsync(CancellationToken.None);
                return QuestionBankQueryResult<InstructorCourseQuestionItem>.Failure(
                    QuestionBankQueryStatus.Conflict, "Cannot update a question that is already used in an exam.");
            }

            await using (var cmd = CreateStoredProcCommand(connection, "dbo.sp_Question_Update", transaction))
            {
                cmd.Parameters.Add(new SqlParameter("@QuestionID", SqlDbType.Int) { Value = questionId });
                cmd.Parameters.Add(new SqlParameter("@QuestionText", SqlDbType.NVarChar, 500) { Value = questionText });
                cmd.Parameters.Add(new SqlParameter("@QuestionType", SqlDbType.NVarChar, 10) { Value = existing.QuestionType });
                cmd.Parameters.Add(new SqlParameter("@ModelAnswer", SqlDbType.NVarChar, 10) { Value = modelAnswer });
                cmd.Parameters.Add(new SqlParameter("@CourseID", SqlDbType.Int) { Value = existing.CourseID });
                await cmd.ExecuteNonQueryAsync(cancellationToken);
            }

            foreach (var (choiceId, choiceText) in choices)
            {
                await using var choiceCmd = CreateStoredProcCommand(connection, "dbo.sp_Choice_Update", transaction);
                choiceCmd.Parameters.Add(new SqlParameter("@QuestionID", SqlDbType.Int) { Value = questionId });
                choiceCmd.Parameters.Add(new SqlParameter("@ChoiceID", SqlDbType.Int) { Value = (int)choiceId });
                choiceCmd.Parameters.Add(new SqlParameter("@ChoiceText", SqlDbType.NVarChar, 300) { Value = choiceText });
                await choiceCmd.ExecuteNonQueryAsync(cancellationToken);
            }

            await transaction.CommitAsync(cancellationToken);

            return QuestionBankQueryResult<InstructorCourseQuestionItem>.Success(new InstructorCourseQuestionItem
            {
                QuestionID = questionId,
                QuestionText = questionText,
                QuestionType = existing.QuestionType,
                ModelAnswer = modelAnswer,
                CourseID = existing.CourseID,
                IsUsedInExam = false,
                Choices = choices.OrderBy(c => c.ChoiceId).Select(c => new InstructorExamChoiceReview
                {
                    Value = c.ChoiceId.ToString(),
                    Text = c.ChoiceText
                }).ToList()
            });
        }
        catch (SqlException ex) when (IsKnownQuestionOrChoiceSqlError(ex.Number))
        {
            await transaction.RollbackAsync(CancellationToken.None);
            return MapKnownSqlError<InstructorCourseQuestionItem>(ex.Number);
        }
        catch
        {
            await transaction.RollbackAsync(CancellationToken.None);
            throw;
        }
    }

    /// <inheritdoc />
    public async Task<QuestionBankQueryResult<bool>> DeleteQuestionAsync(
        int instructorId, int questionId, CancellationToken cancellationToken = default)
    {
        await using var connection = (SqlConnection)await _connectionFactory.CreateConnectionAsync(cancellationToken);

        if (!await InstructorExistsAsync(connection, instructorId, cancellationToken))
        {
            return QuestionBankQueryResult<bool>.Failure(
                QuestionBankQueryStatus.NotFound, "The specified instructor does not exist.");
        }

        var existing = await GetQuestionByIdAsync(connection, questionId, cancellationToken);
        if (existing is null)
        {
            return QuestionBankQueryResult<bool>.Failure(
                QuestionBankQueryStatus.NotFound, "The specified question does not exist.");
        }

        if (!await IsCourseAssignedAsync(connection, instructorId, existing.CourseID, cancellationToken))
        {
            return QuestionBankQueryResult<bool>.Failure(
                QuestionBankQueryStatus.Forbidden, "This question's course is not assigned to the specified instructor.");
        }

        await using var cmd = CreateStoredProcCommand(connection, "dbo.sp_Question_Delete");
        cmd.Parameters.Add(new SqlParameter("@QuestionID", SqlDbType.Int) { Value = questionId });

        try
        {
            await cmd.ExecuteNonQueryAsync(cancellationToken);
            return QuestionBankQueryResult<bool>.Success(true);
        }
        catch (SqlException ex) when (IsKnownQuestionOrChoiceSqlError(ex.Number))
        {
            return MapKnownSqlError<bool>(ex.Number);
        }
    }

    private static bool IsKnownQuestionOrChoiceSqlError(int errorNumber) =>
        errorNumber is (>= 50101 and <= 50121) or (>= 50201 and <= 50223);

    private static QuestionBankQueryResult<T> MapKnownSqlError<T>(int errorNumber) => errorNumber switch
    {
        50104 or 50110 or 50120 or 50201 or 50210 or 50220 =>
            QuestionBankQueryResult<T>.Failure(QuestionBankQueryStatus.NotFound, "The specified resource does not exist."),
        50111 or 50113 or 50121 or 50205 or 50221 or 50222 or 50223 =>
            QuestionBankQueryResult<T>.Failure(QuestionBankQueryStatus.Conflict, "Question is used in an exam or conflicts with existing data."),
        _ =>
            QuestionBankQueryResult<T>.Failure(QuestionBankQueryStatus.InvalidInput, "Invalid question or choice input.")
    };

    private static async Task<bool> InstructorExistsAsync(
        SqlConnection connection, int instructorId, CancellationToken cancellationToken)
    {
        await using var cmd = CreateStoredProcCommand(connection, "dbo.sp_select_instructor");
        cmd.Parameters.Add(new SqlParameter("@instructorid", SqlDbType.Int) { Value = instructorId });
        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
        return await reader.ReadAsync(cancellationToken);
    }

    private static async Task<bool> CourseExistsAsync(
        SqlConnection connection, int courseId, CancellationToken cancellationToken)
    {
        await using var cmd = CreateStoredProcCommand(connection, "dbo.sp_Course_Select");
        cmd.Parameters.Add(new SqlParameter("@CourseID", SqlDbType.Int) { Value = courseId });
        cmd.Parameters.Add(new SqlParameter("@CourseName", SqlDbType.NVarChar, 100) { Value = DBNull.Value });
        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
        return await reader.ReadAsync(cancellationToken);
    }

    private static async Task<bool> IsCourseAssignedAsync(
        SqlConnection connection, int instructorId, int courseId, CancellationToken cancellationToken)
    {
        await using var cmd = CreateStoredProcCommand(connection, "dbo.sp_Teaches_Select");
        cmd.Parameters.Add(new SqlParameter("@InstructorID", SqlDbType.Int) { Value = instructorId });
        cmd.Parameters.Add(new SqlParameter("@CourseID", SqlDbType.Int) { Value = courseId });
        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
        return await reader.ReadAsync(cancellationToken);
    }

    private static async Task<InstructorCourseQuestionItem?> GetQuestionByIdAsync(
        SqlConnection connection, int questionId, CancellationToken cancellationToken)
    {
        await using var cmd = CreateStoredProcCommand(connection, "dbo.sp_Question_Select");
        cmd.Parameters.Add(new SqlParameter("@QuestionID", SqlDbType.Int) { Value = questionId });
        cmd.Parameters.Add(new SqlParameter("@CourseID", SqlDbType.Int) { Value = DBNull.Value });
        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken))
        {
            return null;
        }

        return new InstructorCourseQuestionItem
        {
            QuestionID = reader.GetInt32(reader.GetOrdinal("QuestionID")),
            QuestionText = reader.GetString(reader.GetOrdinal("QuestionText")),
            QuestionType = reader.GetString(reader.GetOrdinal("QuestionType")),
            ModelAnswer = reader.GetString(reader.GetOrdinal("ModelAnswer")),
            CourseID = reader.GetInt32(reader.GetOrdinal("CourseID"))
        };
    }

    private static async Task<List<InstructorCourseQuestionItem>> GetQuestionsByCourseAsync(
        SqlConnection connection, int courseId, CancellationToken cancellationToken)
    {
        var list = new List<InstructorCourseQuestionItem>();
        await using var cmd = CreateStoredProcCommand(connection, "dbo.sp_Question_Select");
        cmd.Parameters.Add(new SqlParameter("@QuestionID", SqlDbType.Int) { Value = DBNull.Value });
        cmd.Parameters.Add(new SqlParameter("@CourseID", SqlDbType.Int) { Value = courseId });
        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);

        var idOrd = reader.GetOrdinal("QuestionID");
        var textOrd = reader.GetOrdinal("QuestionText");
        var typeOrd = reader.GetOrdinal("QuestionType");
        var ansOrd = reader.GetOrdinal("ModelAnswer");
        var courseOrd = reader.GetOrdinal("CourseID");

        while (await reader.ReadAsync(cancellationToken))
        {
            list.Add(new InstructorCourseQuestionItem
            {
                QuestionID = reader.GetInt32(idOrd),
                QuestionText = reader.GetString(textOrd),
                QuestionType = reader.GetString(typeOrd),
                ModelAnswer = reader.GetString(ansOrd),
                CourseID = reader.GetInt32(courseOrd)
            });
        }

        return list;
    }

    private static async Task<Dictionary<int, List<InstructorExamChoiceReview>>> GetChoicesForQuestionsAsync(
        SqlConnection connection, HashSet<int> questionIds, CancellationToken cancellationToken)
    {
        var map = new Dictionary<int, List<InstructorExamChoiceReview>>();
        await using var cmd = CreateStoredProcCommand(connection, "dbo.sp_Choice_Select");
        cmd.Parameters.Add(new SqlParameter("@QuestionID", SqlDbType.Int) { Value = DBNull.Value });
        cmd.Parameters.Add(new SqlParameter("@ChoiceID", SqlDbType.Int) { Value = DBNull.Value });
        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);

        var qIdOrd = reader.GetOrdinal("QuestionID");
        var cIdOrd = reader.GetOrdinal("ChoiceID");
        var textOrd = reader.GetOrdinal("ChoiceText");

        while (await reader.ReadAsync(cancellationToken))
        {
            var qId = reader.GetInt32(qIdOrd);
            if (!questionIds.Contains(qId)) continue;

            if (!map.TryGetValue(qId, out var list))
            {
                list = [];
                map[qId] = list;
            }

            list.Add(new InstructorExamChoiceReview
            {
                Value = reader.GetByte(cIdOrd).ToString(),
                Text = reader.GetString(textOrd)
            });
        }

        return map;
    }

    private static async Task<HashSet<int>> GetUsedQuestionIdsAsync(
        SqlConnection connection, CancellationToken cancellationToken, SqlTransaction? transaction = null)
    {
        var used = new HashSet<int>();
        await using var cmd = CreateStoredProcCommand(connection, "dbo.sp_Exam_Question_Select", transaction);
        cmd.Parameters.Add(new SqlParameter("@ExamID", SqlDbType.Int) { Value = DBNull.Value });
        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);

        var qIdOrd = reader.GetOrdinal("QuestionID");
        while (await reader.ReadAsync(cancellationToken))
        {
            used.Add(reader.GetInt32(qIdOrd));
        }

        return used;
    }

    private static SqlCommand CreateStoredProcCommand(
        SqlConnection connection, string procedureName, SqlTransaction? transaction = null) =>
        new(procedureName, connection, transaction) { CommandType = CommandType.StoredProcedure };
}
