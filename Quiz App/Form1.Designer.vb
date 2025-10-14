<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.LblQustion = New System.Windows.Forms.Label()
        Me.lblOptions = New System.Windows.Forms.GroupBox()
        Me.rdoOption1 = New System.Windows.Forms.RadioButton()
        Me.rdoOption2 = New System.Windows.Forms.RadioButton()
        Me.rdoOption3 = New System.Windows.Forms.RadioButton()
        Me.rdoOption4 = New System.Windows.Forms.RadioButton()
        Me.btnSubmit = New System.Windows.Forms.Button()
        Me.btnNext = New System.Windows.Forms.Button()
        Me.lblFeedback = New System.Windows.Forms.Label()
        Me.lblScore = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(0, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(39, 13)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Label1"
        '
        'LblQustion
        '
        Me.LblQustion.AutoSize = True
        Me.LblQustion.Location = New System.Drawing.Point(535, 119)
        Me.LblQustion.Name = "LblQustion"
        Me.LblQustion.Size = New System.Drawing.Size(0, 13)
        Me.LblQustion.TabIndex = 1
        '
        'lblOptions
        '
        Me.lblOptions.Location = New System.Drawing.Point(12, 36)
        Me.lblOptions.Name = "lblOptions"
        Me.lblOptions.Size = New System.Drawing.Size(200, 55)
        Me.lblOptions.TabIndex = 2
        Me.lblOptions.TabStop = False
        '
        'rdoOption1
        '
        Me.rdoOption1.AutoSize = True
        Me.rdoOption1.Location = New System.Drawing.Point(235, 51)
        Me.rdoOption1.Name = "rdoOption1"
        Me.rdoOption1.Size = New System.Drawing.Size(90, 17)
        Me.rdoOption1.TabIndex = 3
        Me.rdoOption1.TabStop = True
        Me.rdoOption1.Text = "RadioButton1"
        Me.rdoOption1.UseVisualStyleBackColor = True
        '
        'rdoOption2
        '
        Me.rdoOption2.AutoSize = True
        Me.rdoOption2.Location = New System.Drawing.Point(235, 74)
        Me.rdoOption2.Name = "rdoOption2"
        Me.rdoOption2.Size = New System.Drawing.Size(90, 17)
        Me.rdoOption2.TabIndex = 4
        Me.rdoOption2.TabStop = True
        Me.rdoOption2.Text = "RadioButton2"
        Me.rdoOption2.UseVisualStyleBackColor = True
        '
        'rdoOption3
        '
        Me.rdoOption3.AutoSize = True
        Me.rdoOption3.Location = New System.Drawing.Point(235, 96)
        Me.rdoOption3.Name = "rdoOption3"
        Me.rdoOption3.Size = New System.Drawing.Size(90, 17)
        Me.rdoOption3.TabIndex = 5
        Me.rdoOption3.TabStop = True
        Me.rdoOption3.Text = "RadioButton3"
        Me.rdoOption3.UseVisualStyleBackColor = True
        '
        'rdoOption4
        '
        Me.rdoOption4.AutoSize = True
        Me.rdoOption4.Location = New System.Drawing.Point(235, 119)
        Me.rdoOption4.Name = "rdoOption4"
        Me.rdoOption4.Size = New System.Drawing.Size(90, 17)
        Me.rdoOption4.TabIndex = 6
        Me.rdoOption4.TabStop = True
        Me.rdoOption4.Text = "RadioButton4"
        Me.rdoOption4.UseVisualStyleBackColor = True
        '
        'btnSubmit
        '
        Me.btnSubmit.Location = New System.Drawing.Point(411, 51)
        Me.btnSubmit.Name = "btnSubmit"
        Me.btnSubmit.Size = New System.Drawing.Size(75, 23)
        Me.btnSubmit.TabIndex = 7
        Me.btnSubmit.Text = "Submit"
        Me.btnSubmit.UseVisualStyleBackColor = True
        '
        'btnNext
        '
        Me.btnNext.Location = New System.Drawing.Point(411, 80)
        Me.btnNext.Name = "btnNext"
        Me.btnNext.Size = New System.Drawing.Size(75, 23)
        Me.btnNext.TabIndex = 8
        Me.btnNext.Text = "Next"
        Me.btnNext.UseVisualStyleBackColor = True
        '
        'lblFeedback
        '
        Me.lblFeedback.AutoSize = True
        Me.lblFeedback.Location = New System.Drawing.Point(535, 56)
        Me.lblFeedback.Name = "lblFeedback"
        Me.lblFeedback.Size = New System.Drawing.Size(10, 13)
        Me.lblFeedback.TabIndex = 9
        Me.lblFeedback.Text = ":"
        '
        'lblScore
        '
        Me.lblScore.AutoSize = True
        Me.lblScore.Location = New System.Drawing.Point(535, 90)
        Me.lblScore.Name = "lblScore"
        Me.lblScore.Size = New System.Drawing.Size(39, 13)
        Me.lblScore.TabIndex = 10
        Me.lblScore.Text = "Label3"
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.lblScore)
        Me.Controls.Add(Me.lblFeedback)
        Me.Controls.Add(Me.btnNext)
        Me.Controls.Add(Me.btnSubmit)
        Me.Controls.Add(Me.rdoOption4)
        Me.Controls.Add(Me.rdoOption3)
        Me.Controls.Add(Me.rdoOption2)
        Me.Controls.Add(Me.rdoOption1)
        Me.Controls.Add(Me.lblOptions)
        Me.Controls.Add(Me.LblQustion)
        Me.Controls.Add(Me.Label1)
        Me.Name = "Form1"
        Me.Text = "Form1"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents LblQustion As Label
    Friend WithEvents lblOptions As GroupBox
    Friend WithEvents rdoOption1 As RadioButton
    Friend WithEvents rdoOption2 As RadioButton
    Friend WithEvents rdoOption3 As RadioButton
    Friend WithEvents rdoOption4 As RadioButton
    Friend WithEvents btnSubmit As Button
    Friend WithEvents btnNext As Button
    Friend WithEvents lblFeedback As Label
    Friend WithEvents lblScore As Label
End Class
