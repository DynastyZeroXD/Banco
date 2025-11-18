<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Proveedores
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
        Labeltitulo = New Label()
        ButtonCerrar = New Button()
        DataGridView1 = New DataGridView()
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        TextBoxDireccion = New TextBox()
        TextBoxRUC = New TextBox()
        TextBoxNombre = New TextBox()
        TextBoxCodigo = New TextBox()
        ButtonRegistrar = New Button()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Labeltitulo
        ' 
        Labeltitulo.AutoSize = True
        Labeltitulo.Font = New Font("Segoe UI", 24F, FontStyle.Bold)
        Labeltitulo.ForeColor = Color.LightSlateGray
        Labeltitulo.Location = New Point(12, 12)
        Labeltitulo.Name = "Labeltitulo"
        Labeltitulo.Size = New Size(208, 45)
        Labeltitulo.TabIndex = 2
        Labeltitulo.Text = "Proveedores"
        Labeltitulo.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' ButtonCerrar
        ' 
        ButtonCerrar.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        ButtonCerrar.BackColor = Color.White
        ButtonCerrar.FlatAppearance.BorderColor = Color.Gainsboro
        ButtonCerrar.FlatAppearance.MouseDownBackColor = Color.LightSteelBlue
        ButtonCerrar.FlatAppearance.MouseOverBackColor = Color.Gainsboro
        ButtonCerrar.FlatStyle = FlatStyle.Flat
        ButtonCerrar.Font = New Font("Segoe UI", 11F)
        ButtonCerrar.Location = New Point(845, 17)
        ButtonCerrar.Name = "ButtonCerrar"
        ButtonCerrar.Size = New Size(99, 40)
        ButtonCerrar.TabIndex = 3
        ButtonCerrar.Text = "Cerrar"
        ButtonCerrar.UseVisualStyleBackColor = False
        ' 
        ' DataGridView1
        ' 
        DataGridView1.AllowUserToAddRows = False
        DataGridView1.AllowUserToDeleteRows = False
        DataGridView1.AllowUserToResizeColumns = False
        DataGridView1.AllowUserToResizeRows = False
        DataGridView1.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        DataGridView1.BackgroundColor = Color.LightSlateGray
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Location = New Point(431, 93)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.ReadOnly = True
        DataGridView1.Size = New Size(513, 325)
        DataGridView1.TabIndex = 4
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 11F)
        Label1.Location = New Point(22, 96)
        Label1.Name = "Label1"
        Label1.Size = New Size(152, 20)
        Label1.TabIndex = 8
        Label1.Text = "Código de proveedor"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 11F)
        Label2.Location = New Point(22, 144)
        Label2.Name = "Label2"
        Label2.Size = New Size(158, 20)
        Label2.TabIndex = 9
        Label2.Text = "Nombre de proveedor"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 11F)
        Label3.Location = New Point(22, 191)
        Label3.Name = "Label3"
        Label3.Size = New Size(131, 20)
        Label3.TabIndex = 10
        Label3.Text = "RUC de proveedor"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI", 11F)
        Label4.Location = New Point(22, 238)
        Label4.Name = "Label4"
        Label4.Size = New Size(166, 20)
        Label4.TabIndex = 11
        Label4.Text = "Dirección de proveedor"
        ' 
        ' TextBoxDireccion
        ' 
        TextBoxDireccion.Location = New Point(194, 235)
        TextBoxDireccion.MaxLength = 50
        TextBoxDireccion.Name = "TextBoxDireccion"
        TextBoxDireccion.Size = New Size(215, 23)
        TextBoxDireccion.TabIndex = 12
        ' 
        ' TextBoxRUC
        ' 
        TextBoxRUC.Location = New Point(194, 188)
        TextBoxRUC.MaxLength = 50
        TextBoxRUC.Name = "TextBoxRUC"
        TextBoxRUC.Size = New Size(215, 23)
        TextBoxRUC.TabIndex = 13
        ' 
        ' TextBoxNombre
        ' 
        TextBoxNombre.Location = New Point(194, 141)
        TextBoxNombre.MaxLength = 50
        TextBoxNombre.Name = "TextBoxNombre"
        TextBoxNombre.Size = New Size(215, 23)
        TextBoxNombre.TabIndex = 14
        ' 
        ' TextBoxCodigo
        ' 
        TextBoxCodigo.Location = New Point(194, 93)
        TextBoxCodigo.MaxLength = 5
        TextBoxCodigo.Name = "TextBoxCodigo"
        TextBoxCodigo.Size = New Size(215, 23)
        TextBoxCodigo.TabIndex = 15
        ' 
        ' ButtonRegistrar
        ' 
        ButtonRegistrar.BackColor = Color.White
        ButtonRegistrar.FlatAppearance.BorderColor = Color.Gainsboro
        ButtonRegistrar.FlatAppearance.MouseDownBackColor = Color.LightSteelBlue
        ButtonRegistrar.FlatAppearance.MouseOverBackColor = Color.Gainsboro
        ButtonRegistrar.FlatStyle = FlatStyle.Flat
        ButtonRegistrar.Font = New Font("Segoe UI", 11F)
        ButtonRegistrar.Location = New Point(310, 277)
        ButtonRegistrar.Name = "ButtonRegistrar"
        ButtonRegistrar.Size = New Size(99, 40)
        ButtonRegistrar.TabIndex = 16
        ButtonRegistrar.Text = "Registrar"
        ButtonRegistrar.UseVisualStyleBackColor = False
        ' 
        ' Proveedores
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.WhiteSmoke
        ClientSize = New Size(968, 441)
        Controls.Add(ButtonRegistrar)
        Controls.Add(TextBoxCodigo)
        Controls.Add(TextBoxNombre)
        Controls.Add(TextBoxRUC)
        Controls.Add(TextBoxDireccion)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(DataGridView1)
        Controls.Add(ButtonCerrar)
        Controls.Add(Labeltitulo)
        FormBorderStyle = FormBorderStyle.None
        Name = "Proveedores"
        Text = "Proveedores"
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Labeltitulo As Label
    Friend WithEvents ButtonCerrar As Button
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents TextBoxDireccion As TextBox
    Friend WithEvents TextBoxRUC As TextBox
    Friend WithEvents TextBoxNombre As TextBox
    Friend WithEvents TextBoxCodigo As TextBox
    Friend WithEvents ButtonRegistrar As Button
End Class
