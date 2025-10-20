Public Class program

    Module Program
        Sub Main(args As String()
                Console.WriteLine("Hello World!")

            Dim Week2 As New ItemActivation("Mie Ayam", 1000, 10000)
            Console.WriteLine(item)

            Dim box1 As box = New box

            Dim volume As Double = 0.0

            'kubus 1
            box1.setPanjang(6.2)
            box1.setLebar(4)
            box1.setTinggi(3)

            'volume kubus 1
            volume = box1.getVolume
            Console.WriteLine("Volume kubus 1 adalah {0}", box1.getVolume)
            Console.ReadKey()
        End Sub
    End Module
End Class
