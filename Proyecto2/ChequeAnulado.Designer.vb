<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ChequeAnulado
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
        Proveedores = New ComboBox()
        Fecha_Cheque = New DateTimePicker()
        Anular = New Button()
        ButtonCerrar = New Button()
        SuspendLayout()
        ' 
        ' Proveedores
        ' 
        Proveedores.FormattingEnabled = True
        Proveedores.Location = New Point(97, 91)
        Proveedores.Name = "Proveedores"
        Proveedores.Size = New Size(199, 23)
        Proveedores.TabIndex = 0
        ' 
        ' Fecha_Cheque
        ' 
        Fecha_Cheque.Format = DateTimePickerFormat.Short
        Fecha_Cheque.Location = New Point(342, 91)
        Fecha_Cheque.Name = "Fecha_Cheque"
        Fecha_Cheque.Size = New Size(105, 23)
        Fecha_Cheque.TabIndex = 1
        ' 
        ' Anular
        ' 
        Anular.Location = New Point(236, 156)
        Anular.Name = "Anular"
        Anular.Size = New Size(92, 44)
        Anular.TabIndex = 2
        Anular.Text = "Anular "
        Anular.UseVisualStyleBackColor = True
        ' 
        ' ButtonCerrar
        ' 
        ButtonCerrar.Location = New Point(497, 12)
        ButtonCerrar.Margin = New Padding(4, 3, 4, 3)
        ButtonCerrar.Name = "ButtonCerrar"
        ButtonCerrar.Size = New Size(72, 33)
        ButtonCerrar.TabIndex = 31
        ButtonCerrar.Text = "Cerrar"
        ButtonCerrar.UseVisualStyleBackColor = True
        ' 
        ' ChequeAnulado
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(572, 248)
        Controls.Add(ButtonCerrar)
        Controls.Add(Anular)
        Controls.Add(Fecha_Cheque)
        Controls.Add(Proveedores)
        FormBorderStyle = FormBorderStyle.None
        Name = "ChequeAnulado"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Form1"
        ResumeLayout(False)
    End Sub

    Friend WithEvents Proveedores As ComboBox
    Friend WithEvents Fecha_Cheque As DateTimePicker
    Friend WithEvents Anular As Button
    Friend WithEvents ButtonCerrar As Button
End Class
