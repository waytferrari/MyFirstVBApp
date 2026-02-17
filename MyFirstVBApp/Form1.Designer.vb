<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        Me.Miko = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'Miko
        '
        Me.Miko.BackColor = System.Drawing.SystemColors.Highlight
        Me.Miko.BackgroundImage = CType(resources.GetObject("Miko.BackgroundImage"), System.Drawing.Image)
        Me.Miko.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Miko.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.Miko.Font = New System.Drawing.Font("Ravie", 27.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Miko.ForeColor = System.Drawing.SystemColors.ControlLightLight
        Me.Miko.Location = New System.Drawing.Point(-2, 1)
        Me.Miko.Name = "Miko"
        Me.Miko.Size = New System.Drawing.Size(412, 427)
        Me.Miko.TabIndex = 0
        Me.Miko.Text = "MikooO....."
        Me.Miko.UseVisualStyleBackColor = False
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(405, 415)
        Me.Controls.Add(Me.Miko)
        Me.Name = "Form1"
        Me.Text = "Form1"
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents Miko As Button
End Class
