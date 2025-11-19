<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmSerialPort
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
        Me.components = New System.ComponentModel.Container
        Me.cboPorts = New System.Windows.Forms.ComboBox
        Me.Label1 = New System.Windows.Forms.Label
        Me.btnPortClose = New System.Windows.Forms.Button
        Me.SerialPort1 = New System.IO.Ports.SerialPort(Me.components)
        Me.btnSendData = New System.Windows.Forms.Button
        Me.txtData = New System.Windows.Forms.TextBox
        Me.txtPortName = New System.Windows.Forms.TextBox
        Me.rdbTestPort = New System.Windows.Forms.RadioButton
        Me.lblPortTestStatus = New System.Windows.Forms.Label
        Me.lblSendInfo = New System.Windows.Forms.Label
        Me.SuspendLayout()
        '
        'cboPorts
        '
        Me.cboPorts.FormattingEnabled = True
        Me.cboPorts.Location = New System.Drawing.Point(123, 69)
        Me.cboPorts.Name = "cboPorts"
        Me.cboPorts.Size = New System.Drawing.Size(121, 21)
        Me.cboPorts.TabIndex = 56
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(12, 72)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(106, 13)
        Me.Label1.TabIndex = 57
        Me.Label1.Text = "Available Serial Ports"
        '
        'btnPortClose
        '
        Me.btnPortClose.Location = New System.Drawing.Point(403, 381)
        Me.btnPortClose.Name = "btnPortClose"
        Me.btnPortClose.Size = New System.Drawing.Size(75, 23)
        Me.btnPortClose.TabIndex = 58
        Me.btnPortClose.Text = "&Exit"
        Me.btnPortClose.UseVisualStyleBackColor = True
        '
        'btnSendData
        '
        Me.btnSendData.Location = New System.Drawing.Point(15, 155)
        Me.btnSendData.Name = "btnSendData"
        Me.btnSendData.Size = New System.Drawing.Size(92, 29)
        Me.btnSendData.TabIndex = 60
        Me.btnSendData.Text = "Send Heading"
        Me.btnSendData.UseVisualStyleBackColor = True
        '
        'txtData
        '
        Me.txtData.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtData.Location = New System.Drawing.Point(123, 160)
        Me.txtData.Name = "txtData"
        Me.txtData.Size = New System.Drawing.Size(100, 20)
        Me.txtData.TabIndex = 61
        '
        'txtPortName
        '
        Me.txtPortName.Location = New System.Drawing.Point(403, 65)
        Me.txtPortName.Name = "txtPortName"
        Me.txtPortName.Size = New System.Drawing.Size(100, 20)
        Me.txtPortName.TabIndex = 62
        '
        'rdbTestPort
        '
        Me.rdbTestPort.AutoSize = True
        Me.rdbTestPort.Location = New System.Drawing.Point(294, 66)
        Me.rdbTestPort.Name = "rdbTestPort"
        Me.rdbTestPort.Size = New System.Drawing.Size(100, 17)
        Me.rdbTestPort.TabIndex = 63
        Me.rdbTestPort.TabStop = True
        Me.rdbTestPort.Text = "Select and Test"
        Me.rdbTestPort.UseVisualStyleBackColor = True
        '
        'lblPortTestStatus
        '
        Me.lblPortTestStatus.AutoSize = True
        Me.lblPortTestStatus.Location = New System.Drawing.Point(400, 101)
        Me.lblPortTestStatus.Name = "lblPortTestStatus"
        Me.lblPortTestStatus.Size = New System.Drawing.Size(60, 13)
        Me.lblPortTestStatus.TabIndex = 64
        Me.lblPortTestStatus.Text = "Not Tested"
        '
        'lblSendInfo
        '
        Me.lblSendInfo.AutoSize = True
        Me.lblSendInfo.Location = New System.Drawing.Point(250, 163)
        Me.lblSendInfo.Name = "lblSendInfo"
        Me.lblSendInfo.Size = New System.Drawing.Size(0, 13)
        Me.lblSendInfo.TabIndex = 65
        '
        'frmSerialPort
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(516, 431)
        Me.Controls.Add(Me.lblSendInfo)
        Me.Controls.Add(Me.lblPortTestStatus)
        Me.Controls.Add(Me.rdbTestPort)
        Me.Controls.Add(Me.txtPortName)
        Me.Controls.Add(Me.txtData)
        Me.Controls.Add(Me.btnSendData)
        Me.Controls.Add(Me.btnPortClose)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.cboPorts)
        Me.Name = "frmSerialPort"
        Me.Text = "Serial Port Selection for Short Path"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents cboPorts As System.Windows.Forms.ComboBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents btnPortClose As System.Windows.Forms.Button
    Friend WithEvents SerialPort1 As System.IO.Ports.SerialPort
    Friend WithEvents btnSendData As System.Windows.Forms.Button
    Friend WithEvents txtData As System.Windows.Forms.TextBox
    Friend WithEvents txtPortName As System.Windows.Forms.TextBox
    Friend WithEvents rdbTestPort As System.Windows.Forms.RadioButton
    Friend WithEvents lblPortTestStatus As System.Windows.Forms.Label
    Friend WithEvents lblSendInfo As System.Windows.Forms.Label
End Class
