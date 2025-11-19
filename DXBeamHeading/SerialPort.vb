Public Class frmSerialPort

    Private Sub frmSerialPort_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        '
        cboPorts.Items.Clear()

        ' Add all available serial port names to the ComboBox
        For Each sp As String In My.Computer.Ports.SerialPortNames
            cboPorts.Items.Add(sp)
        Next

        ' Select the first item as DEFAULT if any ports are found
        If cboPorts.Items.Count > 0 Then
            cboPorts.SelectedIndex = 0
        End If

        Try
            SelectedPort = cboPorts.SelectedItem.ToString()
            'MessageBox.Show("Port is " & SelectedPort, "Selected Com Port")
        Catch ex As Exception
            MessageBox.Show("None Available!", "Com Port Availability")
            Me.Close()
        End Try
        ''SelectedPort = cboPorts.SelectedItem.ToString()
        txtPortName.Text = SelectedPort 'show Port name selected in textbox

        txtData.Text = ShortPath.ToString 'show Short path heading in textbox

        If PortTestStatus = True Then
            lblPortTestStatus.Text = "Tested OK"
            lblPortTestStatus.ForeColor = Color.Green

        Else
            lblPortTestStatus.Text = "Not Tested"
            lblPortTestStatus.ForeColor = Color.Red

        End If

        ''tnSendData.Focus()

    End Sub

    Private Sub btnPortClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPortClose.Click
        Me.Close()
    End Sub

    Public Sub SendShortPathData()
        '
        If PortTestStatus = True Then 'ok to use port
            If cboPorts.SelectedItem IsNot Nothing Then
                Try
                    ' Configure the SerialPort component
                    SerialPort1.PortName = cboPorts.SelectedItem.ToString()
                    SerialPort1.BaudRate = 9600 ' Set your desired baud rate
                    SerialPort1.DataBits = 8
                    SerialPort1.StopBits = IO.Ports.StopBits.One
                    SerialPort1.Parity = IO.Ports.Parity.None

                    ' Open the serial port
                    SerialPort1.Open()

                    ' Send the text from TextBox1 is better. i.e. no empty string etc.

                    If ((ShortPath >= 0) And (ShortPath <= 360)) Then
                        SerialPort1.Write(ShortPath) 'send shortpath direction to Arduino via port
                    Else
                        MessageBox.Show("Invalid Short Path Heading")
                    End If
                    'SerialPort1.Write(ShortPath) 'send shortpath direction to Arduino via port

                    ' Close the serial port
                    SerialPort1.Close()
                    lblSendInfo.Text = "Heading Sent OK"
                    lblSendInfo.ForeColor = Color.Green

                    If Debug = True Then
                        MessageBox.Show("Text sent successfully!", "Serial Port Communication", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    End If

                Catch ex As Exception
                    lblSendInfo.Text = "Error Heading Not Sent!"
                    lblSendInfo.ForeColor = Color.Red
                    MessageBox.Show("Error sending data: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            Else
                MessageBox.Show("Please select a serial port.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If

        End If


    End Sub

    Public Sub TestPort()
        '

        If cboPorts.SelectedItem IsNot Nothing Then
            Try
                ' Configure the SerialPort component
                SerialPort1.PortName = cboPorts.SelectedItem.ToString()
                SerialPort1.BaudRate = 9600 ' Set your desired baud rate
                SerialPort1.DataBits = 8
                SerialPort1.StopBits = IO.Ports.StopBits.One
                SerialPort1.Parity = IO.Ports.Parity.None

                If Debug = True Then

                End If
                'MessageBox.Show("PortName is " & cboPorts.SelectedItem.ToString(), "Test Port")

                ' Open the serial port
                SerialPort1.Open()
                PortTestStatus = True 'Port has opened ok
                lblPortTestStatus.ForeColor = Color.Green
                lblPortTestStatus.Text = "Tested OK"

                ' Close the serial port
                SerialPort1.Close()

                'If Debug = True Then
                MessageBox.Show("Port " & SelectedPort & " Opened Successfully!", "Serial Port Availability", MessageBoxButtons.OK, MessageBoxIcon.Information)
                'End If

            Catch ex As Exception
                'lblPortTestStatus.ForeColor = Color.Red
                lblPortTestStatus.Text = "Not Tested"
                lblPortTestStatus.ForeColor = Color.Red
                MessageBox.Show("Port Not Available: " & ex.Message, "Port Available Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        Else
            MessageBox.Show("Please select a serial port.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            'lblPortTestStatus.ForeColor = Color.Red
        End If
    End Sub

    Public Sub btnSendData_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSendData.Click
        '
        SendShortPathData()

    End Sub

    Private Sub rdbTestPort_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdbTestPort.CheckedChanged
        '
        'If rdoTestPort.Checked = True Then
        If rdbTestPort.Checked = True Then
            TestPort() ' test port is available
        End If

        'TestPort() ' test port is available
        rdbTestPort.Checked = False

    End Sub

    Private Sub cboPorts_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboPorts.SelectedIndexChanged
        'selection was made

        'txtPortName.Text = cboPorts.SelectedItem.ToString
        SelectedPort = cboPorts.SelectedItem.ToString()
        txtPortName.Text = SelectedPort 'show Port name selected in textbox

    End Sub
End Class