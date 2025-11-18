Imports MySql.Data.MySqlClient

Public Class Cheques
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Close()
    End Sub
    Private Sub anular_cheque_Click(sender As Object, e As EventArgs) Handles anular_cheque.Click
        ChequeAnulado.Show()
    End Sub
    Private Sub CargarProveedores()
        Try
            AbrirConexion()
            Dim consulta As New MySql.Data.MySqlClient.MySqlCommand("SELECT codigo_proveedor FROM proveedores", conexion)
            Dim lector As MySql.Data.MySqlClient.MySqlDataReader = consulta.ExecuteReader()

            Proveedores.Items.Clear() ' Limpia el ComboBox antes de llenarlo

            While lector.Read()
                Proveedores.Items.Add(lector("codigo_proveedor").ToString())
            End While

            lector.Close()
        Catch ex As Exception
            MsgBox("Error al cargar los proveedores: " & ex.Message)
        Finally
            CerrarConexion()
        End Try
    End Sub
    Public Function NumeroALetras(ByVal numero As Decimal) As String
        Try
            ' Limitar el entero a 9 dígitos (hasta 999,999,999)
            Dim entero As Decimal = Math.Truncate(Math.Abs(numero))
            If entero > 999999999D Then
                Return "NÚMERO DEMASIADO GRANDE"
            End If

            Dim centavos As Integer = CInt(Math.Round((Math.Abs(numero) - entero) * 100D))
            Dim n As Long = CLng(entero) ' seguro porque ya limitamos

            If n = 0 AndAlso centavos = 0 Then
                Return "CERO"
            End If

            Dim partes As New List(Of String)

            ' funciones auxiliares
            Dim Unidades = Function(v As Integer) As String
                               Dim u() As String = {"", "uno", "dos", "tres", "cuatro", "cinco", "seis", "siete", "ocho", "nueve"}
                               Return u(v)
                           End Function

            Dim Decenas = Function(v As Integer) As String
                              Dim d() As String = {"", "diez", "veinte", "treinta", "cuarenta", "cincuenta", "sesenta", "setenta", "ochenta", "noventa"}
                              Dim esp() As String = {"diez", "once", "doce", "trece", "catorce", "quince", "dieciséis", "diecisiete", "dieciocho", "diecinueve"}
                              If v < 10 Then
                                  Return Unidades(v)
                              ElseIf v < 20 Then
                                  Return esp(v - 10)
                              Else
                                  Dim dec As Integer = v \ 10
                                  Dim uni As Integer = v Mod 10
                                  If uni = 0 Then
                                      Return d(dec)
                                  ElseIf dec = 2 Then
                                      ' veintiuno, veintidós ...
                                      Return "veinti" & Unidades(uni)
                                  Else
                                      Return d(dec) & " y " & Unidades(uni)
                                  End If
                              End If
                          End Function

            Dim Centenas = Function(v As Integer) As String
                               Dim c() As String = {"", "ciento", "doscientos", "trescientos", "cuatrocientos", "quinientos", "seiscientos", "setecientos", "ochocientos", "novecientos"}
                               If v = 100 Then Return "cien"
                               If v < 100 Then Return Decenas(v)
                               Dim cen As Integer = v \ 100
                               Dim resto As Integer = v Mod 100
                               If resto = 0 Then
                                   Return If(cen = 1, "cien", c(cen))
                               Else
                                   Return c(cen) & " " & Decenas(resto)
                               End If
                           End Function

            Dim GrupoATexto = Function(valor As Integer) As String
                                  If valor = 0 Then Return ""
                                  Return Centenas(valor)
                              End Function

            ' Separar en grupos: millones, miles, unidades
            Dim millones As Integer = CInt(n \ 1000000L)
            Dim restoMillones As Integer = CInt(n Mod 1000000L)
            Dim miles As Integer = CInt(restoMillones \ 1000)
            Dim unidades_ As Integer = CInt(restoMillones Mod 1000)

            If millones > 0 Then
                If millones = 1 Then
                    partes.Add("un millón")
                Else
                    partes.Add(GrupoATexto(millones) & " millones")
                End If
            End If

            If miles > 0 Then
                If miles = 1 Then
                    partes.Add("mil")
                Else
                    partes.Add(GrupoATexto(miles) & " mil")
                End If
            End If

            If unidades_ > 0 Then
                partes.Add(GrupoATexto(unidades_))
            End If

            Dim resultado As String = String.Join(" ", partes).Trim()

            If resultado = "" Then resultado = "cero"

            ' Añadir centavos en formato "CON XX/100" (común para cheques)
            If centavos > 0 Then
                resultado = resultado.ToUpper() & " CON " & centavos.ToString("00") & "/100"
            Else
                resultado = resultado.ToUpper()
            End If

            Return resultado
        Catch
            Return ""
        End Try
    End Function
    Private Sub CargarObjetosGastos()
        Try
            AbrirConexion()
            Dim consulta As New MySql.Data.MySqlClient.MySqlCommand("SELECT detalle FROM objeto_gasto", conexion)
            Dim lector As MySql.Data.MySqlClient.MySqlDataReader = consulta.ExecuteReader()

            objetos_gastos.Items.Clear() ' Limpia el ComboBox antes de llenarlo

            While lector.Read()
                objetos_gastos.Items.Add(lector("detalle").ToString())
            End While

            lector.Close()
        Catch ex As Exception
            MsgBox("Error al cargar los objetos de gastos: " & ex.Message)
        Finally
            CerrarConexion()
        End Try
    End Sub

    Private Sub Cheques_Load_1(sender As Object, e As EventArgs) Handles MyBase.Load
        CargarProveedores()
        CargarObjetosGastos()
        CargarHistorial()
    End Sub
    Private Sub monto_numerico_TextChanged(sender As Object, e As EventArgs) Handles monto_numerico.TextChanged
        If String.IsNullOrWhiteSpace(monto_numerico.Text) Then
            monto_texto.Text = ""
            Return
        End If

        ' Permitir solo dígitos, coma o punto
        If Not System.Text.RegularExpressions.Regex.IsMatch(monto_numerico.Text, "^[0-9.,]+$") Then
            monto_texto.Text = ""
            Return
        End If

        ' Normalizar a punto para parsear
        Dim textoConvertido As String = monto_numerico.Text.Replace(",", ".")

        Dim numeroDecimal As Decimal
        If Not Decimal.TryParse(textoConvertido, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, numeroDecimal) Then
            monto_texto.Text = ""
            Return
        End If

        ' Validar max 2 decimales
        Dim partes() As String = textoConvertido.Split("."c)
        If partes.Length > 1 AndAlso partes(1).Length > 2 Then
            ' limitar a 2 decimales (puedes cortar o informar)
            partes(1) = partes(1).Substring(0, 2)
            monto_numerico.Text = partes(0) & "." & partes(1)
            monto_numerico.SelectionStart = monto_numerico.Text.Length
            Return
        End If

        ' Validar máximo 9 dígitos antes del separador
        Dim enteroTexto As String = partes(0)
        If enteroTexto.Length > 9 Then
            MessageBox.Show("Máximo 9 dígitos permitidos en la parte entera.", "Límite alcanzado", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            ' opcional: recortar a 9 caracteres
            enteroTexto = enteroTexto.Substring(0, 9)
            If partes.Length > 1 Then
                monto_numerico.Text = enteroTexto & "." & partes(1)
            Else
                monto_numerico.Text = enteroTexto
            End If
            monto_numerico.SelectionStart = monto_numerico.Text.Length
            Return
        End If

        ' Actualizar campo de texto en letras
        monto_texto.Text = NumeroALetras(numeroDecimal)
    End Sub

    Private Sub monto_numerico_KeyPress(sender As Object, e As KeyPressEventArgs) Handles monto_numerico.KeyPress
        ' Bloquear espacios
        If e.KeyChar = " "c Then
            e.Handled = True
            Return
        End If

        ' Permitir teclas de control (borrar, retroceso, etc.)
        If Char.IsControl(e.KeyChar) Then
            Return
        End If

        Dim textoActual As String = monto_numerico.Text

        ' Permitir coma
        If e.KeyChar = ","c Then
            If textoActual.Length = 0 OrElse textoActual.Contains(","c) OrElse textoActual.Contains("."c) Then
                e.Handled = True
            End If
            Return
        End If

        ' Permitir punto
        If e.KeyChar = "."c Then
            If textoActual.Length = 0 OrElse textoActual.Contains("."c) OrElse textoActual.Contains(","c) Then
                e.Handled = True
            End If
            Return
        End If

        ' Permitir solo dígitos
        If Not Char.IsDigit(e.KeyChar) Then
            e.Handled = True
            Return
        End If

        ' Validar 2 decimales si ya hay separador (coma o punto)
        Dim separadorPos As Integer = -1
        If textoActual.Contains(","c) Then separadorPos = textoActual.IndexOf(","c)
        If textoActual.Contains("."c) Then
            If separadorPos = -1 Then separadorPos = textoActual.IndexOf("."c)
        End If

        If separadorPos <> -1 Then
            Dim digitosDespues As Integer = textoActual.Length - separadorPos - 1
            If monto_numerico.SelectionStart > separadorPos AndAlso digitosDespues >= 2 Then
                e.Handled = True
            End If
        End If

        ' Validar máximo 9 dígitos en la parte entera (si el cursor está antes del separador)
        Dim enteroTexto As String = textoActual
        Dim idx As Integer = Math.Max(textoActual.IndexOf(","c), textoActual.IndexOf("."c))
        If idx >= 0 Then enteroTexto = textoActual.Substring(0, idx)
        If Not String.IsNullOrEmpty(enteroTexto) AndAlso enteroTexto.Length >= 7 AndAlso monto_numerico.SelectionStart <= enteroTexto.Length Then
            e.Handled = True
        End If
    End Sub

    Private Sub Registro_Click(sender As Object, e As EventArgs) Handles Registro.Click
        Try
            AbrirConexion()
            ' Validar que los campos no estén vacíos
            If String.IsNullOrWhiteSpace(cheque.Text) OrElse String.IsNullOrWhiteSpace(Proveedores.Text) OrElse String.IsNullOrWhiteSpace(monto_numerico.Text) OrElse String.IsNullOrWhiteSpace(monto_texto.Text) OrElse String.IsNullOrWhiteSpace(detalles.Text) OrElse String.IsNullOrWhiteSpace(objetos_gastos.Text) Then
                MsgBox("Por favor, complete todos los campos.")
                Return
            End If

            ' Asegúrese de que en el formulario exista un control DateTimePicker llamado "fecha".
            ' Insertar la fecha junto con los demás campos
            Dim consulta As New MySql.Data.MySqlClient.MySqlCommand("INSERT INTO cheque (numero_cheque, fecha_cheque, n_proveedor, monto_numerico, monto_letra, detalles, objetos_gastos) VALUES (@numero_cheque, @fecha_cheque, @n_proveedor, @monto_numerico, @monto_letra, @detalles, @objetos_gastos)", conexion)

            consulta.Parameters.AddWithValue("@numero_cheque", cheque.Text)
            consulta.Parameters.AddWithValue("@fecha_cheque", Fecha_Cheque.Value.ToString("yyyy-MM-dd"))
            consulta.Parameters.AddWithValue("@n_proveedor", Proveedores.Text)
            consulta.Parameters.AddWithValue("@monto_numerico", monto_numerico.Text)
            consulta.Parameters.AddWithValue("@monto_letra", monto_texto.Text)
            consulta.Parameters.AddWithValue("@detalles", detalles.Text)
            consulta.Parameters.AddWithValue("@objetos_gastos", objetos_gastos.Text)

            consulta.ExecuteNonQuery()

            MsgBox("Cheque registrado con éxito")

            ' Limpiar campos
            cheque.Clear()
            Proveedores.Text = String.Empty
            monto_numerico.Clear()
            monto_texto.Clear()
            detalles.Clear()
            objetos_gastos.Text = String.Empty
            Fecha_Cheque.Value = DateTime.Now

            ' Si tiene un método para recargar historial, puede llamarlo aquí (por ejemplo: CargarHistorialCheques())
        Catch ex As Exception
            MsgBox("Error al registrar cheque: " & ex.Message)
        Finally
            CerrarConexion()
        End Try
    End Sub
    Private Sub CargarHistorial()
        Try
            AbrirConexion()
            ' Cargar historial desde la tabla `cheque`
            Dim consulta As New MySqlCommand("SELECT numero_cheque, fecha_cheque, estado_cheque, n_proveedor, monto_numerico, monto_letra, detalles, objetos_gastos FROM cheque", conexion)
            Dim adaptador As New MySqlDataAdapter(consulta)
            Dim tabla As New DataTable()
            adaptador.Fill(tabla)
            DataGridView1.DataSource = tabla

            ' Renombrar columnas si coinciden con el número de columnas esperado
            If DataGridView1.Columns.Count >= 8 Then
                DataGridView1.Columns(0).HeaderText = "Número Cheque"
                DataGridView1.Columns(1).HeaderText = "Fecha"
                DataGridView1.Columns(2).HeaderText = "Estado"
                DataGridView1.Columns(3).HeaderText = "Proveedor"
                DataGridView1.Columns(4).HeaderText = "Monto"
                DataGridView1.Columns(5).HeaderText = "Monto en Letra"
                DataGridView1.Columns(6).HeaderText = "Detalles"
                DataGridView1.Columns(7).HeaderText = "Objetos de Gastos"
            End If

            ' Ajustar ancho de columnas para ocupar todo el DataGridView
            DataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        Catch ex As Exception
            MsgBox("Error al cargar historial de cheques: " & ex.Message)
        Finally
            CerrarConexion()
        End Try
    End Sub
End Class