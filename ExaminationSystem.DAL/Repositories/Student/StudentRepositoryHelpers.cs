using System.Data;
using ExaminationSystem.Models.Entities;
using ExaminationSystem.Models.ReadModels;
using Microsoft.Data.SqlClient;

namespace ExaminationSystem.DAL.Repositories.Student;

/// <summary>
/// Shared ADO.NET stored procedure helpers for Student repositories.
/// </summary>
internal static class StudentRepositoryHelpers
{
    internal static SqlCommand CreateStoredProcCommand(SqlConnection connection, string procedureName) =>
        new(procedureName, connection) { CommandType = CommandType.StoredProcedure };

    internal static async Task<Models.Entities.Student?> GetStudentByIdAsync(
        SqlConnection connection, int studentId, CancellationToken cancellationToken)
    {
        await using var cmd = CreateStoredProcCommand(connection, "dbo.sp_select_student");
        cmd.Parameters.Add(new SqlParameter("@studentid", SqlDbType.Int) { Value = studentId });
        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);

        if (!await reader.ReadAsync(cancellationToken))
        {
            return null;
        }

        return ReadStudent(reader);
    }

    internal static async Task<List<Models.Entities.Student>> GetAllStudentsAsync(
        SqlConnection connection, CancellationToken cancellationToken)
    {
        var students = new List<Models.Entities.Student>();
        await using var cmd = CreateStoredProcCommand(connection, "dbo.sp_select_student");
        cmd.Parameters.Add(new SqlParameter("@studentid", SqlDbType.Int) { Value = DBNull.Value });
        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);

        var idOrd = reader.GetOrdinal("StudentID");
        var nameOrd = reader.GetOrdinal("StudentName");
        var emailOrd = reader.GetOrdinal("Email");
        var deptOrd = reader.GetOrdinal("DepartmentID");

        while (await reader.ReadAsync(cancellationToken))
        {
            students.Add(new Models.Entities.Student
            {
                StudentID = reader.GetInt32(idOrd),
                StudentName = reader.GetString(nameOrd),
                Email = reader.GetString(emailOrd),
                DepartmentID = reader.GetInt32(deptOrd)
            });
        }

        return students;
    }

    internal static async Task<Course?> GetCourseByIdAsync(
        SqlConnection connection, int courseId, CancellationToken cancellationToken)
    {
        await using var cmd = CreateStoredProcCommand(connection, "dbo.sp_Course_Select");
        cmd.Parameters.Add(new SqlParameter("@CourseID", SqlDbType.Int) { Value = courseId });
        cmd.Parameters.Add(new SqlParameter("@CourseName", SqlDbType.NVarChar, 100) { Value = DBNull.Value });
        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);

        if (!await reader.ReadAsync(cancellationToken))
        {
            return null;
        }

        var descOrd = reader.GetOrdinal("Description");
        return new Course
        {
            CourseID = reader.GetInt32(reader.GetOrdinal("CourseID")),
            CourseName = reader.GetString(reader.GetOrdinal("CourseName")),
            Description = reader.IsDBNull(descOrd) ? null : reader.GetString(descOrd)
        };
    }

    internal static async Task<bool> IsStudentEnrolledAsync(
        SqlConnection connection, int studentId, int courseId, CancellationToken cancellationToken)
    {
        await using var cmd = CreateStoredProcCommand(connection, "dbo.sp_Student_Course_Select");
        cmd.Parameters.Add(new SqlParameter("@StudentID", SqlDbType.Int) { Value = studentId });
        cmd.Parameters.Add(new SqlParameter("@CourseID", SqlDbType.Int) { Value = courseId });
        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
        return await reader.ReadAsync(cancellationToken);
    }

    internal static async Task<List<ExamHeaderRecord>> GetExamsAsync(
        SqlConnection connection, int? examId, int? courseId, CancellationToken cancellationToken)
    {
        var list = new List<ExamHeaderRecord>();
        await using var cmd = CreateStoredProcCommand(connection, "dbo.sp_Exam_Select");
        cmd.Parameters.Add(new SqlParameter("@ExamID", SqlDbType.Int) { Value = examId.HasValue ? examId.Value : DBNull.Value });
        cmd.Parameters.Add(new SqlParameter("@CourseID", SqlDbType.Int) { Value = courseId.HasValue ? courseId.Value : DBNull.Value });
        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);

        var idOrd = reader.GetOrdinal("ExamID");
        var titleOrd = reader.GetOrdinal("Title");
        var dateOrd = reader.GetOrdinal("ExamDate");
        var durOrd = reader.GetOrdinal("Duration");
        var courseIdOrd = reader.GetOrdinal("CourseID");
        var courseNameOrd = reader.GetOrdinal("CourseName");

        while (await reader.ReadAsync(cancellationToken))
        {
            list.Add(new ExamHeaderRecord(
                reader.GetInt32(idOrd),
                reader.GetString(titleOrd),
                reader.GetDateTime(dateOrd),
                reader.GetInt32(durOrd),
                reader.GetInt32(courseIdOrd),
                reader.GetString(courseNameOrd)));
        }

        return list;
    }

    internal static async Task<List<StudentExamRowRecord>> GetStudentExamRowsAsync(
        SqlConnection connection, int? studentId, int? examId, CancellationToken cancellationToken)
    {
        var list = new List<StudentExamRowRecord>();
        await using var cmd = CreateStoredProcCommand(connection, "dbo.sp_Student_Exam_Select");
        cmd.Parameters.Add(new SqlParameter("@StudentID", SqlDbType.Int) { Value = studentId.HasValue ? studentId.Value : DBNull.Value });
        cmd.Parameters.Add(new SqlParameter("@ExamID", SqlDbType.Int) { Value = examId.HasValue ? examId.Value : DBNull.Value });
        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);

        var sIdOrd = reader.GetOrdinal("StudentID");
        var sNameOrd = reader.GetOrdinal("StudentName");
        var eIdOrd = reader.GetOrdinal("ExamID");
        var titleOrd = reader.GetOrdinal("Title");
        var scoreOrd = reader.GetOrdinal("Score");
        var startOrd = reader.GetOrdinal("StartTime");
        var submitOrd = reader.GetOrdinal("SubmitTime");

        while (await reader.ReadAsync(cancellationToken))
        {
            list.Add(new StudentExamRowRecord(
                reader.GetInt32(sIdOrd),
                reader.GetString(sNameOrd),
                reader.GetInt32(eIdOrd),
                reader.GetString(titleOrd),
                reader.IsDBNull(scoreOrd) ? null : reader.GetDecimal(scoreOrd),
                reader.GetDateTime(startOrd),
                reader.IsDBNull(submitOrd) ? null : reader.GetDateTime(submitOrd)));
        }

        return list;
    }

    internal static async Task<List<ReportExamQuestionRecord>> GetReportExamQuestionsAsync(
        SqlConnection connection, int examId, CancellationToken cancellationToken)
    {
        var list = new List<ReportExamQuestionRecord>();
        await using var cmd = CreateStoredProcCommand(connection, "dbo.sp_Report_ExamQuestions");
        cmd.Parameters.Add(new SqlParameter("@ExamID", SqlDbType.Int) { Value = examId });
        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);

        var qNumOrd = reader.GetOrdinal("QuestionNumber");
        var qIdOrd = reader.GetOrdinal("QuestionID");
        var qTextOrd = reader.GetOrdinal("QuestionText");
        var qTypeOrd = reader.GetOrdinal("QuestionType");
        var choiceAOrd = reader.GetOrdinal("ChoiceA");
        var choiceBOrd = reader.GetOrdinal("ChoiceB");
        var choiceCOrd = reader.GetOrdinal("ChoiceC");
        var choiceDOrd = reader.GetOrdinal("ChoiceD");

        while (await reader.ReadAsync(cancellationToken))
        {
            var qNumber = Convert.ToInt32(reader.GetValue(qNumOrd));
            var qId = reader.GetInt32(qIdOrd);
            var qText = reader.GetString(qTextOrd);
            var qType = reader.GetString(qTypeOrd);

            var choices = new List<StudentExamChoiceItem>();
            if (string.Equals(qType, "MCQ", StringComparison.OrdinalIgnoreCase))
            {
                AddChoiceIfPresent(choices, "1", reader, choiceAOrd);
                AddChoiceIfPresent(choices, "2", reader, choiceBOrd);
                AddChoiceIfPresent(choices, "3", reader, choiceCOrd);
                AddChoiceIfPresent(choices, "4", reader, choiceDOrd);
            }

            list.Add(new ReportExamQuestionRecord(qNumber, qId, qText, qType, choices));
        }

        return list;
    }

    internal static async Task<Dictionary<int, (string? StudentAnswer, byte? Grade)>> GetStudentExamQuestionRowsAsync(
        SqlConnection connection, int studentId, int examId, CancellationToken cancellationToken)
    {
        var map = new Dictionary<int, (string?, byte?)>();
        await using var cmd = CreateStoredProcCommand(connection, "dbo.sp_Student_Exam_Question_Select");
        cmd.Parameters.Add(new SqlParameter("@StudentID", SqlDbType.Int) { Value = studentId });
        cmd.Parameters.Add(new SqlParameter("@ExamID", SqlDbType.Int) { Value = examId });
        cmd.Parameters.Add(new SqlParameter("@QuestionID", SqlDbType.Int) { Value = DBNull.Value });
        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);

        var qIdOrd = reader.GetOrdinal("QuestionID");
        var ansOrd = reader.GetOrdinal("StudentAnswer");
        var gradeOrd = reader.GetOrdinal("Grade");

        while (await reader.ReadAsync(cancellationToken))
        {
            var qId = reader.GetInt32(qIdOrd);
            var ans = reader.IsDBNull(ansOrd) ? null : reader.GetString(ansOrd);
            byte? grade = reader.IsDBNull(gradeOrd) ? null : reader.GetByte(gradeOrd);
            map[qId] = (ans, grade);
        }

        return map;
    }

    internal static async Task<Dictionary<int, int>> GetQuestionCountsByExamAsync(
        SqlConnection connection, CancellationToken cancellationToken)
    {
        var counts = new Dictionary<int, int>();
        await using var cmd = CreateStoredProcCommand(connection, "dbo.sp_Exam_Question_Select");
        cmd.Parameters.Add(new SqlParameter("@ExamID", SqlDbType.Int) { Value = DBNull.Value });
        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);

        var examIdOrd = reader.GetOrdinal("ExamID");
        while (await reader.ReadAsync(cancellationToken))
        {
            var examId = reader.GetInt32(examIdOrd);
            counts[examId] = counts.GetValueOrDefault(examId, 0) + 1;
        }

        return counts;
    }

    private static Models.Entities.Student ReadStudent(SqlDataReader reader) => new()
    {
        StudentID = reader.GetInt32(reader.GetOrdinal("StudentID")),
        StudentName = reader.GetString(reader.GetOrdinal("StudentName")),
        Email = reader.GetString(reader.GetOrdinal("Email")),
        DepartmentID = reader.GetInt32(reader.GetOrdinal("DepartmentID"))
    };

    private static void AddChoiceIfPresent(
        List<StudentExamChoiceItem> choices, string value, SqlDataReader reader, int ordinal)
    {
        if (!reader.IsDBNull(ordinal))
        {
            choices.Add(new StudentExamChoiceItem
            {
                Value = value,
                Text = reader.GetString(ordinal)
            });
        }
    }

    internal sealed record ExamHeaderRecord(
        int ExamID, string Title, DateTime ExamDate, int Duration, int CourseID, string CourseName);

    internal sealed record StudentExamRowRecord(
        int StudentID, string StudentName, int ExamID, string Title, decimal? Score, DateTime StartTime, DateTime? SubmitTime);

    internal sealed record ReportExamQuestionRecord(
        int QuestionNumber, int QuestionID, string QuestionText, string QuestionType, List<StudentExamChoiceItem> Choices);
}
