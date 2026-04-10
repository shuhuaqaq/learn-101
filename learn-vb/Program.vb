Imports System
Imports System.IO

Module Program
    Dim manager As StudentManager
    
    Sub Main(args As String())
        ' 初始化学生管理器
        Dim dataPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "students_data.csv")
        manager = New StudentManager(dataPath)
        
        ' 显示主菜单
        ShowMainMenu()
    End Sub
    
    ''' <summary>
    ''' 主菜单
    ''' </summary>
    Sub ShowMainMenu()
        Dim continueLoop = True
        
        While continueLoop
            Console.Clear()
            Console.WriteLine("=" & New String("="c, 50))
            Console.WriteLine("☆ 学生成绩管理系统 ☆".PadLeft(35))
            Console.WriteLine("=" & New String("="c, 50))
            Console.WriteLine()
            Console.WriteLine("当前学生总数: " & manager.GetStudentCount())
            Console.WriteLine()
            Console.WriteLine("1. 添加学生")
            Console.WriteLine("2. 查看所有学生")
            Console.WriteLine("3. 查询学生信息")
            Console.WriteLine("4. 修改学生成绩")
            Console.WriteLine("5. 删除学生")
            Console.WriteLine("6. 统计分析")
            Console.WriteLine("7. 示例数据")
            Console.WriteLine("0. 退出程序")
            Console.WriteLine()
            Console.Write("请选择操作 (0-7): ")
            
            Dim choice = Console.ReadLine()
            
            Select Case choice
                Case "1"
                    AddStudentMenu()
                Case "2"
                    ViewAllStudents()
                Case "3"
                    QueryStudentMenu()
                Case "4"
                    UpdateStudentMenu()
                Case "5"
                    DeleteStudentMenu()
                Case "6"
                    StatisticsMenu()
                Case "7"
                    AddSampleData()
                Case "0"
                    Console.WriteLine("感谢使用学生成绩管理系统，再见！")
                    continueLoop = False
                Case Else
                    Console.WriteLine("无效的选择，请重试")
                    Console.ReadLine()
            End Select
        End While
    End Sub
    
    ''' <summary>
    ''' 添加学生菜单
    ''' </summary>
    Sub AddStudentMenu()
        Console.Clear()
        Console.WriteLine("=== 添加学生 ===")
        Console.WriteLine()
        
        Console.Write("姓名: ")
        Dim name = Console.ReadLine()
        
        Console.Write("年龄: ")
        Dim age As Integer
        If Not Integer.TryParse(Console.ReadLine(), age) Then
            Console.WriteLine("输入错误，请输入数字")
            Console.ReadLine()
            Return
        End If
        
        Console.Write("班级: ")
        Dim classRoom = Console.ReadLine()
        
        Console.Write("语文成绩 (0-100): ")
        Dim chinese As Double
        If Not Double.TryParse(Console.ReadLine(), chinese) Then
            Console.WriteLine("输入错误，请输入数字")
            Console.ReadLine()
            Return
        End If
        
        Console.Write("英语成绩 (0-100): ")
        Dim english As Double
        If Not Double.TryParse(Console.ReadLine(), english) Then
            Console.WriteLine("输入错误，请输入数字")
            Console.ReadLine()
            Return
        End If
        
        Console.Write("科学成绩 (0-100): ")
        Dim science As Double
        If Not Double.TryParse(Console.ReadLine(), science) Then
            Console.WriteLine("输入错误，请输入数字")
            Console.ReadLine()
            Return
        End If
        
        If manager.AddStudent(name, age, classRoom, chinese, english, science) Then
            Console.WriteLine()
            Console.WriteLine("✓ 学生添加成功！")
        Else
            Console.WriteLine()
            Console.WriteLine("✗ 学生添加失败")
        End If
        
        Console.WriteLine()
        Console.Write("按任意键继续...")
        Console.ReadLine()
    End Sub
    
    ''' <summary>
    ''' 查看所有学生
    ''' </summary>
    Sub ViewAllStudents()
        Console.Clear()
        Console.WriteLine("=== 所有学生信息 ===")
        Console.WriteLine()
        
        Dim students = manager.GetAllStudents()
        
        If students.Count = 0 Then
            Console.WriteLine("暂无学生数据，请添加学生")
        Else
            For Each student In students
                student.Display()
                Console.WriteLine()
            Next
        End If
        
        Console.Write("按任意键继续...")
        Console.ReadLine()
    End Sub
    
    ''' <summary>
    ''' 查询学生菜单
    ''' </summary>
    Sub QueryStudentMenu()
        Console.Clear()
        Console.WriteLine("=== 查询学生 ===")
        Console.WriteLine()
        Console.WriteLine("1. 按ID查询")
        Console.WriteLine("2. 按班级查询")
        Console.WriteLine("3. 按成绩范围查询")
        Console.Write("请选择 (1-3): ")
        
        Dim choice = Console.ReadLine()
        
        Select Case choice
            Case "1"
                Console.Write("请输入学生ID: ")
                Dim id As Integer
                If Integer.TryParse(Console.ReadLine(), id) Then
                    Dim student = manager.GetStudent(id)
                    If student IsNot Nothing Then
                        Console.WriteLine()
                        student.Display()
                    Else
                        Console.WriteLine("找不到该学生")
                    End If
                Else
                    Console.WriteLine("输入错误")
                End If
            
            Case "2"
                Console.Write("请输入班级: ")
                Dim className = Console.ReadLine()
                Dim students = manager.GetStudentsByClass(className)
                Console.WriteLine()
                
                If students.Count = 0 Then
                    Console.WriteLine("该班级暂无学生")
                Else
                    For Each student In students
                        student.Display()
                        Console.WriteLine()
                    Next
                End If
            
            Case "3"
                Console.Write("最低成绩: ")
                Dim minScore As Double
                Console.Write("最高成绩: ")
                Dim maxScore As Double
                
                If Double.TryParse(Console.ReadLine(), minScore) AndAlso 
                   Double.TryParse(Console.ReadLine(), maxScore) Then
                    Dim students = manager.GetStudentsByAverageScore(minScore, maxScore)
                    Console.WriteLine()
                    
                    If students.Count = 0 Then
                        Console.WriteLine("该范围内暂无学生")
                    Else
                        For Each student In students
                            student.Display()
                            Console.WriteLine()
                        Next
                    End If
                Else
                    Console.WriteLine("输入错误")
                End If
        End Select
        
        Console.Write("按任意键继续...")
        Console.ReadLine()
    End Sub
    
    ''' <summary>
    ''' 修改学生菜单
    ''' </summary>
    Sub UpdateStudentMenu()
        Console.Clear()
        Console.WriteLine("=== 修改学生成绩 ===")
        Console.WriteLine()
        
        Console.Write("请输入学生ID: ")
        Dim id As Integer
        If Not Integer.TryParse(Console.ReadLine(), id) Then
            Console.WriteLine("输入错误")
            Console.ReadLine()
            Return
        End If
        
        Dim student = manager.GetStudent(id)
        If student Is Nothing Then
            Console.WriteLine("找不到该学生")
            Console.ReadLine()
            Return
        End If
        
        Console.WriteLine()
        Console.WriteLine("当前信息:")
        student.Display()
        Console.WriteLine()
        
        Console.Write("新语文成绩: ")
        Dim chinese As Double = Double.Parse(Console.ReadLine())
        
        Console.Write("新英语成绩: ")
        Dim english As Double = Double.Parse(Console.ReadLine())
        
        Console.Write("新科学成绩: ")
        Dim science As Double = Double.Parse(Console.ReadLine())
        
        If manager.UpdateStudent(id, student.Name, student.Age, student.ClassName, chinese, english, science) Then
            Console.WriteLine()
            Console.WriteLine("✓ 学生成绩更新成功！")
            student.Display()
        Else
            Console.WriteLine()
            Console.WriteLine("✗ 更新失败")
        End If
        
        Console.WriteLine()
        Console.Write("按任意键继续...")
        Console.ReadLine()
    End Sub
    
    ''' <summary>
    ''' 删除学生菜单
    ''' </summary>
    Sub DeleteStudentMenu()
        Console.Clear()
        Console.WriteLine("=== 删除学生 ===")
        Console.WriteLine()
        
        Console.Write("请输入学生ID: ")
        Dim id As Integer
        If Not Integer.TryParse(Console.ReadLine(), id) Then
            Console.WriteLine("输入错误")
            Console.ReadLine()
            Return
        End If
        
        Dim student = manager.GetStudent(id)
        If student Is Nothing Then
            Console.WriteLine("找不到该学生")
            Console.ReadLine()
            Return
        End If
        
        Console.WriteLine()
        Console.WriteLine("确认删除以下学生？")
        student.Display()
        Console.WriteLine()
        Console.Write("确认删除？ (Y/N): ")
        
        If Console.ReadLine().ToUpper() = "Y" Then
            If manager.DeleteStudent(id) Then
                Console.WriteLine("✓ 学生已删除")
            Else
                Console.WriteLine("✗ 删除失败")
            End If
        Else
            Console.WriteLine("取消删除")
        End If
        
        Console.WriteLine()
        Console.Write("按任意键继续...")
        Console.ReadLine()
    End Sub
    
    ''' <summary>
    ''' 统计分析菜单
    ''' </summary>
    Sub StatisticsMenu()
        Console.Clear()
        Console.WriteLine("=== 统计分析 ===")
        Console.WriteLine()
        
        Dim topStudent = manager.GetTopStudent()
        If topStudent IsNot Nothing Then
            Console.WriteLine("最高分学生:")
            topStudent.Display()
            Console.WriteLine()
        End If
        
        Console.Write("查询班级平均分 - 输入班级名称: ")
        Dim className = Console.ReadLine()
        Dim avg = manager.GetClassAverage(className)
        
        If avg > 0 Then
            Console.WriteLine("班级 " & className & " 的平均分: " & avg)
        Else
            Console.WriteLine("该班级暂无数据")
        End If
        
        Console.WriteLine()
        Console.Write("按任意键继续...")
        Console.ReadLine()
    End Sub
    
    ''' <summary>
    ''' 添加示例数据
    ''' </summary>
    Sub AddSampleData()
        Console.WriteLine("正在添加示例数据...")
        
        manager.Clear()
        
        ' 添加示例学生
        manager.AddStudent("张三", 18, "高一（1）班", 85, 90, 88)
        manager.AddStudent("李四", 18, "高一（1）班", 92, 95, 91)
        manager.AddStudent("王五", 18, "高一（2）班", 78, 82, 80)
        manager.AddStudent("刘六", 18, "高一（2）班", 88, 85, 89)
        manager.AddStudent("陈七", 18, "高一（1）班", 95, 93, 96)
        manager.AddStudent("杨八", 18, "高一（2）班", 72, 75, 73)
        
        Console.WriteLine("✓ 已添加 6 条示例数据")
        Console.WriteLine()
        Console.Write("按任意键继续...")
        Console.ReadLine()
    End Sub
End Module
