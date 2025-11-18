<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class InicioSesion
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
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

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Panel1 = New Panel()
        Panel2 = New Panel()
        Button1 = New Button()
        Label4 = New Label()
        Label3 = New Label()
        TextBox2 = New TextBox()
        TextBox1 = New TextBox()
        Label2 = New Label()
        LabelLogo1 = New Label()
        Label1 = New Label()
        Salir = New Button()
        Panel1.SuspendLayout()
        Panel2.SuspendLayout()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        Panel1.BackColor = Color.White
        Panel1.Controls.Add(Panel2)
        Panel1.Location = New Point(370, 0)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(446, 489)
        Panel1.TabIndex = 0
        ' 
        ' Panel2
        ' 
        Panel2.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        Panel2.BackColor = Color.WhiteSmoke
        Panel2.Controls.Add(Salir)
        Panel2.Controls.Add(Button1)
        Panel2.Controls.Add(Label4)
        Panel2.Controls.Add(Label3)
        Panel2.Controls.Add(TextBox2)
        Panel2.Controls.Add(TextBox1)
        Panel2.Controls.Add(Label2)
        Panel2.Location = New Point(15, 12)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(419, 465)
        Panel2.TabIndex = 0
        ' 
        ' Button1
        ' 
        Button1.BackColor = Color.White
        Button1.FlatAppearance.BorderColor = Color.Gainsboro
        Button1.FlatStyle = FlatStyle.Flat
        Button1.Location = New Point(54, 262)
        Button1.Name = "Button1"
        Button1.Size = New Size(297, 36)
        Button1.TabIndex = 10
        Button1.Text = "Entrar"
        Button1.UseVisualStyleBackColor = False
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI", 11F)
        Label4.Location = New Point(54, 222)
        Label4.Name = "Label4"
        Label4.Size = New Size(86, 20)
        Label4.TabIndex = 9
        Label4.Text = "Contraseña:"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 11F)
        Label3.Location = New Point(54, 184)
        Label3.Name = "Label3"
        Label3.Size = New Size(62, 20)
        Label3.TabIndex = 8
        Label3.Text = "Usuario:"
        ' 
        ' TextBox2
        ' 
        TextBox2.Location = New Point(172, 219)
        TextBox2.Name = "TextBox2"
        TextBox2.Size = New Size(179, 23)
        TextBox2.TabIndex = 5
        ' 
        ' TextBox1
        ' 
        TextBox1.Location = New Point(172, 181)
        TextBox1.Name = "TextBox1"
        TextBox1.Size = New Size(179, 23)
        TextBox1.TabIndex = 4
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 28F, FontStyle.Bold)
        Label2.ForeColor = Color.LightSlateGray
        Label2.Location = New Point(54, 113)
        Label2.Name = "Label2"
        Label2.Size = New Size(297, 51)
        Label2.TabIndex = 3
        Label2.Text = "Inicio de sesión"
        Label2.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' LabelLogo1
        ' 
        LabelLogo1.AutoSize = True
        LabelLogo1.Font = New Font("Segoe UI", 42F, FontStyle.Bold)
        LabelLogo1.ForeColor = Color.WhiteSmoke
        LabelLogo1.Location = New Point(36, 156)
        LabelLogo1.Name = "LabelLogo1"
        LabelLogo1.Size = New Size(290, 74)
        LabelLogo1.TabIndex = 1
        LabelLogo1.Text = "PanaBank"
        LabelLogo1.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 18F, FontStyle.Bold)
        Label1.ForeColor = Color.WhiteSmoke
        Label1.Location = New Point(58, 230)
        Label1.Name = "Label1"
        Label1.Size = New Size(243, 32)
        Label1.TabIndex = 2
        Label1.Text = "El banco de Panamá"
        Label1.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Salir
        ' 
        Salir.Location = New Point(341, 3)
        Salir.Name = "Salir"
        Salir.Size = New Size(75, 36)
        Salir.TabIndex = 3
        Salir.Text = "Salir"
        Salir.UseVisualStyleBackColor = True
        ' 
        ' InicioSesion
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.LightSlateGray
        ClientSize = New Size(816, 489)
        Controls.Add(Label1)
        Controls.Add(LabelLogo1)
        Controls.Add(Panel1)
        FormBorderStyle = FormBorderStyle.None
        MaximumSize = New Size(816, 489)
        MinimumSize = New Size(816, 489)
        Name = "InicioSesion"
        StartPosition = FormStartPosition.CenterScreen
        Text = "InicioSesion"
        Panel1.ResumeLayout(False)
        Panel2.ResumeLayout(False)
        Panel2.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents LabelLogo1 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Label2 As Label
    Friend WithEvents TextBox2 As TextBox
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents Button1 As Button
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Salir As Button
End Class
