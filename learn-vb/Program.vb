Imports System

Module Program
    Sub Main(args As String())
        ' Visual Basic 学习和演示程序
        Console.WriteLine("=== Visual Basic 学习项目 ===")
        Console.WriteLine()

        ' 示例 1: 基础输出
        BasicExample()
        Console.WriteLine()

        ' 示例 2: 变量和数据类型
        VariablesExample()
        Console.WriteLine()

        ' 示例 3: 条件语句
        ConditionalExample()
        Console.WriteLine()

        ' 示例 4: 循环
        LoopsExample()
        Console.WriteLine()

        ' 示例 5: 函数
        FunctionsExample()
    End Sub

    ' 示例 1: 基础输出
    Sub BasicExample()
        Console.WriteLine("--- 基础示例 ---")
        Console.WriteLine("Hello Visual Basic!")
        Console.WriteLine("当前时间: " & Now.ToString("yyyy-MM-dd HH:mm:ss"))
    End Sub

    ' 示例 2: 变量和数据类型
    Sub VariablesExample()
        Console.WriteLine("--- 变量和数据类型 ---")
        
        Dim name As String = "张三"
        Dim age As Integer = 25
        Dim height As Double = 1.75
        Dim isStudent As Boolean = True
        
        Console.WriteLine("姓名: " & name)
        Console.WriteLine("年龄: " & age)
        Console.WriteLine("身高: " & height & " 米")
        Console.WriteLine("是否学生: " & isStudent)
    End Sub

    ' 示例 3: 条件语句
    Sub ConditionalExample()
        Console.WriteLine("--- 条件语句 ---")
        
        Dim score As Integer = 85
        
        If score >= 90 Then
            Console.WriteLine("成绩: A (优秀)")
        ElseIf score >= 80 Then
            Console.WriteLine("成绩: B (良好)")
        ElseIf score >= 70 Then
            Console.WriteLine("成绩: C (及格)")
        Else
            Console.WriteLine("成绩: D (不及格)")
        End If
    End Sub

    ' 示例 4: 循环
    Sub LoopsExample()
        Console.WriteLine("--- 循环 ---")
        
        ' For 循环
        Console.WriteLine("For 循环 (1 到 5):")
        For i = 1 To 5
            Console.WriteLine("  数字: " & i)
        Next
        
        ' While 循环
        Console.WriteLine("While 循环:")
        Dim count As Integer = 1
        While count <= 3
            Console.WriteLine("  计数: " & count)
            count += 1
        End While
    End Sub

    ' 示例 5: 函数
    Sub FunctionsExample()
        Console.WriteLine("--- 函数 ---")
        
        Dim sum As Integer = Add(10, 20)
        Dim product As Integer = Multiply(5, 6)
        
        Console.WriteLine("10 + 20 = " & sum)
        Console.WriteLine("5 × 6 = " & product)
    End Sub

    ' 加法函数
    Function Add(a As Integer, b As Integer) As Integer
        Return a + b
    End Function

    ' 乘法函数
    Function Multiply(a As Integer, b As Integer) As Integer
        Return a * b
    End Function
End Module
