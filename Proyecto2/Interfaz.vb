Public Class Interfaz
    'Funcion para abrir formularios hijos dentro del panel dentro de otro formulario
    Private formularioActual As Form = Nothing
    Private Sub openChildForm(formularioHijo As Form)
        If formularioActual IsNot Nothing Then
            formularioActual.Close()
        End If
        formularioActual = formularioHijo
        formularioHijo.TopLevel = False
        formularioHijo.FormBorderStyle = FormBorderStyle.None
        formularioHijo.Dock = DockStyle.Fill
        PanelFormularios.Controls.Add(formularioHijo)
        PanelFormularios.Tag = formularioHijo
        formularioHijo.BringToFront()
        formularioHijo.Show()
    End Sub
    Private Sub ButtonDepositos_Click(sender As Object, e As EventArgs) Handles ButtonDepositos.Click
        openChildForm(New Depositos())
    End Sub
    Private Sub ButtonProveedores_Click(sender As Object, e As EventArgs) Handles ButtonProveedores.Click
        openChildForm(New Proveedores())
    End Sub
    Private Sub ButtonConciciliacion_Click(sender As Object, e As EventArgs) Handles ButtonComisiones.Click
        openChildForm(New Conciliacion())
    End Sub
    Private Sub ButtonCerrarSesion_Click(sender As Object, e As EventArgs) Handles ButtonCerrarSesion.Click
        InicioSesion.Show()
        Me.Close()
    End Sub
    Private Sub ButtonCheques_Click(sender As Object, e As EventArgs) Handles ButtonCheques.Click
        openChildForm(New Cheques())
    End Sub
End Class
