Public Class box
    Public panjang As Double
    Public lebar As Double
    Public tinggi As Double

    Public Sub setPanjang(ByVal p As Double)
        panjang = p
    End Sub
    Public Sub setLebar(ByVal l As Double)
        lebar = lebar
    End Sub
    Public Sub setTinggi(ByVal t As Double)
        tinggi = t
    End Sub
    Public Function getVolume() As Double
        Return panjang * lebar * tinggi
    End Function
End Class
