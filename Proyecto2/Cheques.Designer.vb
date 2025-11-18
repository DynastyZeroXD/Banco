<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Cheques
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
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

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Label1 = New Label()
        DataGridView1 = New DataGridView()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        Label5 = New Label()
        Label6 = New Label()
        Label7 = New Label()
        cheque = New TextBox()
        Fecha_Cheque = New DateTimePicker()
        monto_numerico = New TextBox()
        monto_texto = New TextBox()
        detalles = New TextBox()
        Registro = New Button()
        anular_cheque = New Button()
        Proveedores = New ComboBox()
        objetos_gastos = New ComboBox()
        Button1 = New Button()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 24.25F, FontStyle.Bold)
        Label1.ForeColor = Color.LightSlateGray
        Label1.Location = New Point(13, 19)
        Label1.Margin = New Padding(4, 0, 4, 0)
        Label1.Name = "Label1"
        Label1.Size = New Size(329, 45)
        Label1.TabIndex = 12
        Label1.Text = "Módulo de Cheques"
        ' 
        ' DataGridView1
        ' 
        DataGridView1.BackgroundColor = Color.LightSlateGray
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Location = New Point(392, 91)
        DataGridView1.Margin = New Padding(4, 3, 4, 3)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.Size = New Size(511, 339)
        DataGridView1.TabIndex = 13
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(20, 99)
        Label2.Margin = New Padding(4, 0, 4, 0)
        Label2.Name = "Label2"
        Label2.Size = New Size(86, 20)
        Label2.TabIndex = 14
        Label2.Text = "N° Cheques"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(20, 145)
        Label3.Margin = New Padding(4, 0, 4, 0)
        Label3.Name = "Label3"
        Label3.Size = New Size(122, 20)
        Label3.TabIndex = 15
        Label3.Text = "Fecha de Cheque"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label4.Location = New Point(20, 192)
        Label4.Margin = New Padding(4, 0, 4, 0)
        Label4.Name = "Label4"
        Label4.Size = New Size(77, 20)
        Label4.TabIndex = 16
        Label4.Text = "Proveedor"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label5.Location = New Point(20, 242)
        Label5.Margin = New Padding(4, 0, 4, 0)
        Label5.Name = "Label5"
        Label5.Size = New Size(57, 20)
        Label5.TabIndex = 17
        Label5.Text = "Monto "
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label6.Location = New Point(20, 321)
        Label6.Margin = New Padding(4, 0, 4, 0)
        Label6.Name = "Label6"
        Label6.Size = New Size(63, 20)
        Label6.TabIndex = 18
        Label6.Text = "Detalles"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label7.Location = New Point(20, 395)
        Label7.Margin = New Padding(4, 0, 4, 0)
        Label7.Name = "Label7"
        Label7.Size = New Size(129, 20)
        Label7.TabIndex = 19
        Label7.Text = "Objetos de gastos"
        ' 
        ' cheque
        ' 
        cheque.Font = New Font("Segoe UI", 9.75F)
        cheque.Location = New Point(125, 99)
        cheque.Margin = New Padding(4, 3, 4, 3)
        cheque.Multiline = True
        cheque.Name = "cheque"
        cheque.Size = New Size(118, 20)
        cheque.TabIndex = 20
        cheque.TextAlign = HorizontalAlignment.Center
        ' 
        ' Fecha_Cheque
        ' 
        Fecha_Cheque.Format = DateTimePickerFormat.Short
        Fecha_Cheque.Location = New Point(169, 145)
        Fecha_Cheque.Margin = New Padding(4, 3, 4, 3)
        Fecha_Cheque.Name = "Fecha_Cheque"
        Fecha_Cheque.Size = New Size(97, 23)
        Fecha_Cheque.TabIndex = 23
        ' 
        ' monto_numerico
        ' 
        monto_numerico.Font = New Font("Segoe UI", 9.75F)
        monto_numerico.Location = New Point(94, 242)
        monto_numerico.Margin = New Padding(4, 3, 4, 3)
        monto_numerico.Multiline = True
        monto_numerico.Name = "monto_numerico"
        monto_numerico.Size = New Size(202, 27)
        monto_numerico.TabIndex = 24
        ' 
        ' monto_texto
        ' 
        monto_texto.Font = New Font("Segoe UI", 7.75F)
        monto_texto.Location = New Point(25, 276)
        monto_texto.Margin = New Padding(4, 3, 4, 3)
        monto_texto.Multiline = True
        monto_texto.Name = "monto_texto"
        monto_texto.ReadOnly = True
        monto_texto.Size = New Size(342, 42)
        monto_texto.TabIndex = 25
        ' 
        ' detalles
        ' 
        detalles.Font = New Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        detalles.Location = New Point(25, 348)
        detalles.Margin = New Padding(4, 3, 4, 3)
        detalles.Multiline = True
        detalles.Name = "detalles"
        detalles.Size = New Size(342, 27)
        detalles.TabIndex = 26
        ' 
        ' Registro
        ' 
        Registro.Location = New Point(507, 449)
        Registro.Margin = New Padding(4, 3, 4, 3)
        Registro.Name = "Registro"
        Registro.Size = New Size(131, 46)
        Registro.TabIndex = 28
        Registro.Text = "Registrar cheque"
        Registro.UseVisualStyleBackColor = True
        ' 
        ' anular_cheque
        ' 
        anular_cheque.Location = New Point(716, 449)
        anular_cheque.Margin = New Padding(4, 3, 4, 3)
        anular_cheque.Name = "anular_cheque"
        anular_cheque.Size = New Size(133, 46)
        anular_cheque.TabIndex = 29
        anular_cheque.Text = "Anular Cheque"
        anular_cheque.UseVisualStyleBackColor = True
        ' 
        ' Proveedores
        ' 
        Proveedores.FormattingEnabled = True
        Proveedores.Location = New Point(114, 193)
        Proveedores.Name = "Proveedores"
        Proveedores.Size = New Size(228, 23)
        Proveedores.TabIndex = 31
        ' 
        ' objetos_gastos
        ' 
        objetos_gastos.FormattingEnabled = True
        objetos_gastos.Location = New Point(25, 418)
        objetos_gastos.Name = "objetos_gastos"
        objetos_gastos.Size = New Size(347, 23)
        objetos_gastos.TabIndex = 32
        ' 
        ' Button1
        ' 
        Button1.Location = New Point(807, 19)
        Button1.Margin = New Padding(4, 3, 4, 3)
        Button1.Name = "Button1"
        Button1.Size = New Size(120, 45)
        Button1.TabIndex = 30
        Button1.Text = "Cerrar"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' Cheques
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(961, 516)
        Controls.Add(objetos_gastos)
        Controls.Add(Proveedores)
        Controls.Add(Button1)
        Controls.Add(anular_cheque)
        Controls.Add(Registro)
        Controls.Add(detalles)
        Controls.Add(monto_texto)
        Controls.Add(monto_numerico)
        Controls.Add(Fecha_Cheque)
        Controls.Add(cheque)
        Controls.Add(Label7)
        Controls.Add(Label6)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(DataGridView1)
        Controls.Add(Label1)
        FormBorderStyle = FormBorderStyle.None
        Margin = New Padding(4, 3, 4, 3)
        Name = "Cheques"
        Text = "Módulo de Cheques"
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents cheque As TextBox
    Friend WithEvents Fecha_Cheque As DateTimePicker
    Friend WithEvents monto_numerico As TextBox
    Friend WithEvents monto_texto As TextBox
    Friend WithEvents detalles As TextBox
    Friend WithEvents Registro As Button
    Friend WithEvents anular_cheque As Button
    Friend WithEvents Proveedores As ComboBox
    Friend WithEvents objetos_gastos As ComboBox
    Friend WithEvents Button1 As Button
End Class
