Public Class Form1

    Dim questions() As String = {
        "Which language is primarily used for Android app development?",
        "What does 'HTML' stand for?",
        "Which company developed the Windows operating system?",
        "What does 'CPU' stand for?",
        "Which programming language is known for its snake logo?",
        "What is the primary use of SQL?",
        "Which of these is a version control system?",
        "What does 'RAM' stand for in computers?",
        "Which protocol is commonly used to browse the web?",
        "What does 'API' stand for?"
    }

        Dim options(,) As String = {
            {"Java", "Swift", "Python", "Ruby"},
            {"HyperText Markup Language", "Hyperlink Machine Language", "HyperText Markdown Language", "HighText Markup Language"},
            {"Apple", "Google", "Microsoft", "IBM"},
            {"Central Processing Unit", "Computer Personal Unit", "Central Programming Unit", "Computer Processing Unit"},
            {"Python", "Java", "C++", "Perl"},
            {"Structured Query Language", "Simple Query Language", "Sequential Query Language", "Statement Question Language"},
            {"Git", "Docker", "Kubernetes", "Jenkins"},
            {"Random Access Memory", "Readily Available Memory", "Rapid Access Memory", "Run Access Memory"},
            {"HTTP", "FTP", "SMTP", "DNS"},
            {"Application Programming Interface", "Applied Programming Internet", "Advanced Programming Interface", "Application Program Interaction"}
        }

        Dim correctAnswers() As Integer = {0, 0, 2, 0, 0, 0, 0, 0, 0, 0}

        Dim currentQuestionIndex As Integer = 0
        Dim score As Integer = 0

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadQuestion(currentQuestionIndex)
        lblScore.Text = "Score: 0"
        lblFeedback.Text = ""
        btnNext.Enabled = False
    End Sub

    Private Sub LoadQuestion(index As Integer)
        lblOptions.Text = questions(index)

        rdoOption1.Text = options(index, 0)
        rdoOption2.Text = options(index, 1)
        rdoOption3.Text = options(index, 2)
        rdoOption4.Text = options(index, 3)

        rdoOption1.Checked = False
        rdoOption2.Checked = False
        rdoOption3.Checked = False
        rdoOption4.Checked = False
        lblFeedback.Text = ""

        btnSubmit.Enabled = True
        btnNext.Enabled = False
    End Sub

    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click
        Dim selectedIndex As Integer = -1

        If rdoOption1.Checked Then selectedIndex = 0
        If rdoOption2.Checked Then selectedIndex = 1
        If rdoOption3.Checked Then selectedIndex = 2
        If rdoOption4.Checked Then selectedIndex = 3

        If selectedIndex = -1 Then
            MessageBox.Show("Please select an answer!", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        btnSubmit.Enabled = False

        If selectedIndex = correctAnswers(currentQuestionIndex) Then
            lblFeedback.Text = "Correct!"
            lblFeedback.ForeColor = Color.Green
            score += 1
            lblScore.Text = $"Score: {score}"
        Else
            lblFeedback.Text = $"Wrong! Correct answer: {options(currentQuestionIndex, correctAnswers(currentQuestionIndex))}"
            lblFeedback.ForeColor = Color.Red
        End If

        btnNext.Enabled = True
    End Sub

    Private Sub btnNext_Click(sender As Object, e As EventArgs) Handles btnNext.Click
        currentQuestionIndex += 1

        If currentQuestionIndex >= questions.Length Then
            MessageBox.Show($"Quiz finished! Your final score is {score} out of {questions.Length}.", "Quiz Complete", MessageBoxButtons.OK, MessageBoxIcon.Information)
            btnNext.Enabled = False
            btnSubmit.Enabled = False
            Return
        End If

        LoadQuestion(currentQuestionIndex)
    End Sub
End Class
