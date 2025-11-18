<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Interfaz
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
        PanelFormularios = New Panel()
        LabelLogo2 = New Label()
        PanelLogo = New Panel()
        LabelLogo1 = New Label()
        TableLayoutBotones = New TableLayoutPanel()
        ButtonProveedores = New Button()
        ButtonCheques = New Button()
        ButtonDepositos = New Button()
        ButtonComisiones = New Button()
        ButtonCerrarSesion = New Button()
        PanelFormularios.SuspendLayout()
        PanelLogo.SuspendLayout()
        TableLayoutBotones.SuspendLayout()
        SuspendLayout()
        ' 
        ' PanelFormularios
        ' 
        PanelFormularios.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        PanelFormularios.BackColor = Color.WhiteSmoke
        PanelFormularios.Controls.Add(LabelLogo2)
        PanelFormularios.Location = New Point(23, 144)
        PanelFormularios.Name = "PanelFormularios"
        PanelFormularios.Size = New Size(984, 500)
        PanelFormularios.TabIndex = 2
        ' 
        ' LabelLogo2
        ' 
        LabelLogo2.Anchor = AnchorStyles.None
        LabelLogo2.AutoSize = True
        LabelLogo2.BackColor = Color.WhiteSmoke
        LabelLogo2.Font = New Font("Segoe UI", 52F, FontStyle.Bold)
        LabelLogo2.ForeColor = Color.LightSlateGray
        LabelLogo2.Location = New Point(308, 192)
        LabelLogo2.Name = "LabelLogo2"
        LabelLogo2.Size = New Size(363, 93)
        LabelLogo2.TabIndex = 1
        LabelLogo2.Text = "PanaBank"
        LabelLogo2.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' PanelLogo
        ' 
        PanelLogo.BackColor = Color.LightSlateGray
        PanelLogo.Controls.Add(LabelLogo1)
        PanelLogo.Dock = DockStyle.Top
        PanelLogo.Location = New Point(0, 0)
        PanelLogo.Name = "PanelLogo"
        PanelLogo.Size = New Size(1030, 72)
        PanelLogo.TabIndex = 3
        ' 
        ' LabelLogo1
        ' 
        LabelLogo1.AutoSize = True
        LabelLogo1.Font = New Font("Segoe UI", 24F, FontStyle.Bold)
        LabelLogo1.ForeColor = Color.WhiteSmoke
        LabelLogo1.Location = New Point(12, 15)
        LabelLogo1.Name = "LabelLogo1"
        LabelLogo1.Size = New Size(167, 45)
        LabelLogo1.TabIndex = 0
        LabelLogo1.Text = "PanaBank"
        LabelLogo1.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' TableLayoutBotones
        ' 
        TableLayoutBotones.BackColor = Color.WhiteSmoke
        TableLayoutBotones.ColumnCount = 8
        TableLayoutBotones.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 23F))
        TableLayoutBotones.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 105F))
        TableLayoutBotones.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 105F))
        TableLayoutBotones.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 105F))
        TableLayoutBotones.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 105F))
        TableLayoutBotones.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        TableLayoutBotones.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 116F))
        TableLayoutBotones.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 25F))
        TableLayoutBotones.Controls.Add(ButtonProveedores, 4, 0)
        TableLayoutBotones.Controls.Add(ButtonCheques, 1, 0)
        TableLayoutBotones.Controls.Add(ButtonDepositos, 2, 0)
        TableLayoutBotones.Controls.Add(ButtonComisiones, 3, 0)
        TableLayoutBotones.Controls.Add(ButtonCerrarSesion, 6, 0)
        TableLayoutBotones.Dock = DockStyle.Top
        TableLayoutBotones.Location = New Point(0, 72)
        TableLayoutBotones.Name = "TableLayoutBotones"
        TableLayoutBotones.RowCount = 1
        TableLayoutBotones.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        TableLayoutBotones.Size = New Size(1030, 46)
        TableLayoutBotones.TabIndex = 4
        ' 
        ' ButtonProveedores
        ' 
        ButtonProveedores.Dock = DockStyle.Fill
        ButtonProveedores.FlatAppearance.BorderColor = Color.WhiteSmoke
        ButtonProveedores.FlatAppearance.BorderSize = 0
        ButtonProveedores.FlatAppearance.CheckedBackColor = Color.LightSteelBlue
        ButtonProveedores.FlatAppearance.MouseDownBackColor = Color.LightSteelBlue
        ButtonProveedores.FlatAppearance.MouseOverBackColor = Color.Gainsboro
        ButtonProveedores.FlatStyle = FlatStyle.Flat
        ButtonProveedores.Font = New Font("Segoe UI", 11F)
        ButtonProveedores.Location = New Point(341, 3)
        ButtonProveedores.Name = "ButtonProveedores"
        ButtonProveedores.Size = New Size(99, 40)
        ButtonProveedores.TabIndex = 3
        ButtonProveedores.Text = "Proveedores"
        ButtonProveedores.UseVisualStyleBackColor = True
        ' 
        ' ButtonCheques
        ' 
        ButtonCheques.Dock = DockStyle.Fill
        ButtonCheques.FlatAppearance.BorderColor = Color.WhiteSmoke
        ButtonCheques.FlatAppearance.BorderSize = 0
        ButtonCheques.FlatAppearance.CheckedBackColor = Color.LightSteelBlue
        ButtonCheques.FlatAppearance.MouseDownBackColor = Color.LightSteelBlue
        ButtonCheques.FlatAppearance.MouseOverBackColor = Color.Gainsboro
        ButtonCheques.FlatStyle = FlatStyle.Flat
        ButtonCheques.Font = New Font("Segoe UI", 11F)
        ButtonCheques.Location = New Point(26, 3)
        ButtonCheques.Name = "ButtonCheques"
        ButtonCheques.Size = New Size(99, 40)
        ButtonCheques.TabIndex = 0
        ButtonCheques.Text = "Cheques"
        ButtonCheques.UseVisualStyleBackColor = True
        ' 
        ' ButtonDepositos
        ' 
        ButtonDepositos.Dock = DockStyle.Fill
        ButtonDepositos.FlatAppearance.BorderColor = Color.WhiteSmoke
        ButtonDepositos.FlatAppearance.BorderSize = 0
        ButtonDepositos.FlatAppearance.CheckedBackColor = Color.LightSteelBlue
        ButtonDepositos.FlatAppearance.MouseDownBackColor = Color.LightSteelBlue
        ButtonDepositos.FlatAppearance.MouseOverBackColor = Color.Gainsboro
        ButtonDepositos.FlatStyle = FlatStyle.Flat
        ButtonDepositos.Font = New Font("Segoe UI", 11F)
        ButtonDepositos.Location = New Point(131, 3)
        ButtonDepositos.Name = "ButtonDepositos"
        ButtonDepositos.Size = New Size(99, 40)
        ButtonDepositos.TabIndex = 1
        ButtonDepositos.Text = "Depósitos"
        ButtonDepositos.UseVisualStyleBackColor = True
        ' 
        ' ButtonComisiones
        ' 
        ButtonComisiones.Dock = DockStyle.Fill
        ButtonComisiones.FlatAppearance.BorderColor = Color.WhiteSmoke
        ButtonComisiones.FlatAppearance.BorderSize = 0
        ButtonComisiones.FlatAppearance.CheckedBackColor = Color.LightSteelBlue
        ButtonComisiones.FlatAppearance.MouseDownBackColor = Color.LightSteelBlue
        ButtonComisiones.FlatAppearance.MouseOverBackColor = Color.Gainsboro
        ButtonComisiones.FlatStyle = FlatStyle.Flat
        ButtonComisiones.Font = New Font("Segoe UI", 11F)
        ButtonComisiones.Location = New Point(236, 3)
        ButtonComisiones.Name = "ButtonComisiones"
        ButtonComisiones.Size = New Size(99, 40)
        ButtonComisiones.TabIndex = 2
        ButtonComisiones.Text = "Conciliación"
        ButtonComisiones.UseVisualStyleBackColor = True
        ' 
        ' ButtonCerrarSesion
        ' 
        ButtonCerrarSesion.Dock = DockStyle.Fill
        ButtonCerrarSesion.FlatAppearance.BorderColor = Color.WhiteSmoke
        ButtonCerrarSesion.FlatAppearance.BorderSize = 0
        ButtonCerrarSesion.FlatAppearance.CheckedBackColor = Color.LightSteelBlue
        ButtonCerrarSesion.FlatAppearance.MouseDownBackColor = Color.LightSteelBlue
        ButtonCerrarSesion.FlatAppearance.MouseOverBackColor = Color.Gainsboro
        ButtonCerrarSesion.FlatStyle = FlatStyle.Flat
        ButtonCerrarSesion.Font = New Font("Segoe UI", 11F)
        ButtonCerrarSesion.Location = New Point(892, 3)
        ButtonCerrarSesion.Name = "ButtonCerrarSesion"
        ButtonCerrarSesion.Size = New Size(110, 40)
        ButtonCerrarSesion.TabIndex = 3
        ButtonCerrarSesion.Text = "Cerrar sesión"
        ButtonCerrarSesion.UseVisualStyleBackColor = True
        ' 
        ' Interfaz
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        ClientSize = New Size(1030, 668)
        Controls.Add(TableLayoutBotones)
        Controls.Add(PanelLogo)
        Controls.Add(PanelFormularios)
        FormBorderStyle = FormBorderStyle.None
        MinimumSize = New Size(1030, 648)
        Name = "Interfaz"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Interfaz"
        PanelFormularios.ResumeLayout(False)
        PanelFormularios.PerformLayout()
        PanelLogo.ResumeLayout(False)
        PanelLogo.PerformLayout()
        TableLayoutBotones.ResumeLayout(False)
        ResumeLayout(False)
    End Sub
    Friend WithEvents PanelFormularios As Panel
    Friend WithEvents PanelLogo As Panel
    Friend WithEvents LabelLogo1 As Label
    Friend WithEvents TableLayoutBotones As TableLayoutPanel
    Friend WithEvents ButtonCheques As Button
    Friend WithEvents ButtonDepositos As Button
    Friend WithEvents ButtonComisiones As Button
    Friend WithEvents ButtonCerrarSesion As Button
    Friend WithEvents LabelLogo2 As Label
    Friend WithEvents ButtonProveedores As Button

End Class
