Public Class Form1
    '设置
    '记录是否开启音效
    Dim isSound As Boolean = True
    '记录飞行键
    Dim fly_code As Integer = Asc("w")
    '记录技能键
    Dim skill_code As Integer = Asc("d")

    '物理属性
    '小鸟垂直速度
    Dim bird_v As Integer = -15
    '小鸟加速度
    Dim bird_a As Integer = 1.5
    '管道相对小鸟的水平移动速度
    Dim pipe_v As Integer = 10
    '背景物体的移动速度
    Dim background_v As Integer = 5

    '游戏属性
    '记录分数
    Dim score As Integer
    '记录生命值
    Dim health As Integer
    '记录技能冷却时间
    Dim skill As Integer
    '保护时间
    Dim protection_time As Integer = 0
    '技能冷却时间
    Dim skill_time As Integer = 0
    '技能1的最大冷却时间
    Dim skill_time1 As Integer = 990 * 5
    '技能2的最大冷却时间
    Dim skill_time2 As Integer = 990 * 20
    '游戏场景
    Dim game_scene As String

    '辅助变量
    '位置
    Dim loca As Point
    '尺寸
    Dim sz As Size
    Dim n As Integer
    Dim k As Integer = 1

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer.Tick
        '如果游戏场景为“游戏”时
        If game_scene = "game" Then
            '鸟移动
            birdMove(Bird)
            '背景物体移动
            backgroundMove(background4)
            backgroundMove(background3)
            backgroundMove(background2)
            backgroundMove(background1)
            cloudMove(cloud)
            pipeMove(pipe11, pipe12)
            pipeMove(pipe21, pipe22)
            pipeMove(pipe31, pipe32)
            '受伤检测
            checkDeath()
            '死亡检测
            If health = 0 Then
                toEnd()
            End If
            '计分
            addScore(Bird, pipe11)
            addScore(Bird, pipe21)
            addScore(Bird, pipe31)
            '无敌时间减少
            If protection_time > 0 Then
                protection_time = protection_time - 33
                If protection_time = 0 Then
                    protection.Visible = False
                End If
            End If
            '技能冷却时间减少
            If skill_time > 0 Then skill_time = skill_time - 33
            Dim x As Integer = skill_time / 990
            Scoreboard.Text = "分数:" + Str(score) + vbCrLf + "生命:" + Str(health) + vbCrLf + "技能:" + Str(x)
        ElseIf game_scene = "main" Then
            '主界面的物体移动
            birdMove(Bird)
            backgroundMove(background4)
            backgroundMove(background3)
            backgroundMove(background2)
            backgroundMove(background1)
            cloudMove(cloud)
        End If
    End Sub
    Sub birdMove(Bird As Label)
        If game_scene = "game" Then
            loca.X = Bird.Location.X
            loca.Y = Bird.Location.Y + bird_v
            Bird.Location = loca
            protection.Location = loca
            bird_v = bird_v + bird_a
        ElseIf game_scene = "main" Then
            loca.X = Bird.Location.X
            loca.Y = Bird.Location.Y + 5 * k
            Bird.Location = loca
            n = n + 1
            If n = 10 Then
                n = 0
                k = -k
            End If
        End If
    End Sub
    Sub backgroundMove(Background As Label)
        loca.X = Background.Location.X - background_v
        loca.Y = Background.Location.Y
        Background.Location = loca
        If Background.Location.X < -600 Then
            loca.X = Background.Location.X + 4 * 520
            loca.Y = Background.Location.Y
            Background.Location = loca
        End If
    End Sub
    Sub cloudMove(cloud As Label)
        Randomize()
        loca.X = cloud.Location.X - background_v
        loca.Y = cloud.Location.Y
        cloud.Location = loca
        If cloud.Location.X < -1200 Then
            loca.X = 1800
            loca.Y = Rnd() * 400
            cloud.Location = loca
        End If
    End Sub
    Function checkCrush(Bird As Label, pipe1 As Label, pipe2 As Label) As Boolean
        Dim A As Boolean = Bird.Location.X > pipe1.Location.X - 85
        Dim B As Boolean = Bird.Location.X < pipe1.Location.X + 185
        Dim C As Boolean = Bird.Location.Y < pipe1.Location.Y + 990
        Dim D As Boolean = Bird.Location.Y > pipe2.Location.Y - 70
        checkCrush = A And B And (C Or D)
    End Function
    Function checkOut(Bird As Label) As Boolean
        Dim A As Boolean = Bird.Location.Y > 720
        Dim B As Boolean = Bird.Location.Y < -10
        checkOut = A Or B
    End Function
    Sub checkDeath()
        Dim A As Boolean = checkCrush(Bird, pipe11, pipe12)
        Dim B As Boolean = checkCrush(Bird, pipe21, pipe22)
        Dim C As Boolean = checkCrush(Bird, pipe31, pipe32)
        Dim O As Boolean = checkOut(Bird)
        If (A Or B Or C Or O) And protection_time = 0 Then
            health = health - 1
            protection_time = 990
            protection.Visible = True
            If isSound = True Then
                If health <> 0 Then
                    My.Computer.Audio.Play(My.Resources.crush, AudioPlayMode.Background)
                Else
                    My.Computer.Audio.Play(My.Resources.die, AudioPlayMode.Background)
                End If
            End If
        End If
    End Sub
    Sub addScore(Bird As Label, pipe As Label)
        If Bird.Location.X = pipe.Location.X + 200 Then
            score = score + 1
        End If
    End Sub
    Sub pipeMove(pipe1 As Label, pipe2 As Label)
        Randomize()
        loca.X = pipe1.Location.X - pipe_v
        loca.Y = pipe1.Location.Y
        pipe1.Location = loca
        loca.Y = pipe2.Location.Y
        pipe2.Location = loca
        If pipe1.Location.X < -200 Then
            loca.X = pipe1.Location.X + 1800
            loca.Y = -350 - Rnd() * 600
            pipe1.Location = loca
            loca.Y = pipe1.Location.Y + Rnd() * 100 + 1150
            pipe2.Location = loca
        End If
    End Sub

    Private Sub Form1_KeyPress(sender As Object, e As KeyPressEventArgs) Handles Me.KeyPress
        If game_scene = "game" Then
            If e.KeyChar = Chr(fly_code) Then
                bird_v = -15
            End If
            If e.KeyChar = Chr(skill_code) Then
                If skill = 1 And skill_time = 0 And (Bird.Location.Y < 175 Or Bird.Location.Y > 600) Then
                    skill_time = skill_time1
                    If Bird.Location.Y < 190 Then
                        loca.X = Bird.Location.X
                        loca.Y = 600
                        Bird.Location = loca
                        bird_v = 0
                    Else
                        loca.X = Bird.Location.X
                        loca.Y = 175
                        Bird.Location = loca
                        bird_v = 0
                    End If
                ElseIf skill = 2 And skill_time = 0 Then
                    skill_time = skill_time2
                    protection_time = 990 * 2
                    protection.Visible = True
                End If
            End If
        ElseIf game_scene = "end" Then
            If e.KeyChar = "r" Then
                initGame()
            End If
        ElseIf game_scene = "main" Then
            If fly_code = 0 Then
                fly_code = Asc(e.KeyChar)
                MsgBox("飞行键设置成功")
                setFly.Text = "设置飞行键"
                setFly.Enabled = True
                toOption()
            End If
            If skill_code = 0 Then
                skill_code = Asc(e.KeyChar)
                MsgBox("技能键设置成功")
                setSkill.Text = "设置技能键"
                setSkill.Enabled = True
                toOption()
            End If
        End If
    End Sub
    Private Sub play_Click(sender As Object, e As EventArgs) Handles playButton.Click, replay.Click
        If isSound = True Then
            My.Computer.Audio.Play(My.Resources.click, AudioPlayMode.Background)
        End If
        toSkill()
    End Sub
    Private Sub optionButton_Click(sender As Object, e As EventArgs) Handles optionButton.Click
        If isSound = True Then
            My.Computer.Audio.Play(My.Resources.click, AudioPlayMode.Background)
        End If
        toOption()
    End Sub
    Private Sub exitButton_Click(sender As Object, e As EventArgs) Handles exitButton.Click
        If isSound = True Then
            My.Computer.Audio.Play(My.Resources.click, AudioPlayMode.Background)
        End If
        End
    End Sub
    Private Sub main_Click(sender As Object, e As EventArgs) Handles main.Click
        If isSound = True Then
            My.Computer.Audio.Play(My.Resources.click, AudioPlayMode.Background)
        End If
        toMain()
    End Sub
    Private Sub skill1_Click(sender As Object, e As EventArgs) Handles skill1.Click
        If isSound = True Then
            My.Computer.Audio.Play(My.Resources.click, AudioPlayMode.Background)
        End If
        skill = 1
        line1.Visible = True
        line2.Visible = True
        toGame()
    End Sub
    Private Sub skill2_Click(sender As Object, e As EventArgs) Handles skill2.Click
        If isSound = True Then
            My.Computer.Audio.Play(My.Resources.click, AudioPlayMode.Background)
        End If
        skill = 2
        toGame()
    End Sub
    Private Sub skill3_Click(sender As Object, e As EventArgs) Handles skill3.Click
        If isSound = True Then
            My.Computer.Audio.Play(My.Resources.click, AudioPlayMode.Background)
        End If
        skill = 3
        toGame()
    End Sub
    Private Sub pause_Click(sender As Object, e As EventArgs) Handles pause.Click
        If isSound = True Then
            My.Computer.Audio.Play(My.Resources.click, AudioPlayMode.Background)
        End If
        toPause()
    End Sub
    Private Sub continueButton_Click(sender As Object, e As EventArgs) Handles continueButton.Click
        If isSound = True Then
            My.Computer.Audio.Play(My.Resources.click, AudioPlayMode.Background)
        End If
        game_scene = "game"
        continueButton.Visible = False
        replay.Visible = False
        main.Visible = False
        exitButton.Visible = False
        Me.Focus()
        pause.Visible = True
    End Sub
    Private Sub sound_Click(sender As Object, e As EventArgs) Handles sound.Click
        If isSound = True Then
            My.Computer.Audio.Play(My.Resources.click, AudioPlayMode.Background)
        End If
        If isSound = True Then
            isSound = False
            sound.Text = "音效：关闭"
        Else
            isSound = True
            sound.Text = "音效：开启"
        End If
    End Sub
    Private Sub Setfly_Click(sender As Object, e As EventArgs) Handles setFly.Click
        If isSound = True Then
            My.Computer.Audio.Play(My.Resources.click, AudioPlayMode.Background)
        End If
        If fly_code <> 0 Then
            fly_code = 0
            setFly.Text = "按下飞行键"
            setSkill.Visible = False
            sound.Visible = False
            setFly.Visible = False
            main.Visible = False
            setFly.Enabled = False
            Me.Focus()
            setFly.Visible = True
        End If
    End Sub
    Private Sub setSkill_Click(sender As Object, e As EventArgs) Handles setSkill.Click
        If isSound = True Then
            My.Computer.Audio.Play(My.Resources.click, AudioPlayMode.Background)
        End If
        If skill_code <> 0 Then
            skill_code = 0
            setSkill.Text = "按下技能键"
            setSkill.Visible = False
            sound.Visible = False
            setFly.Visible = False
            main.Visible = False
            setSkill.Enabled = False
            Me.Focus()
            setSkill.Visible = True
        End If
    End Sub
    Sub toMain()
        initGame()
        pause.Visible = False
        game_scene = "main"
        sound.Visible = False
        setFly.Visible = False
        continueButton.Visible = False
        playButton.Visible = True
        optionButton.Visible = True
        exitButton.Visible = True
        replay.Visible = False
        main.Visible = False
        title.Visible = True
        setSkill.Visible = False
        line1.Visible = False
        line2.Visible = False
    End Sub
    Sub toOption()
        title.Visible = False
        playButton.Visible = False
        optionButton.Visible = False
        exitButton.Visible = False
        setSkill.Visible = True
        sound.Visible = True
        setFly.Visible = True
        main.Visible = True
    End Sub
    Sub toSkill()
        continueButton.Visible = False
        title.Visible = False
        main.Visible = False
        playButton.Visible = False
        optionButton.Visible = False
        exitButton.Visible = False
        replay.Visible = False
        skill1.Visible = True
        skill2.Visible = True
        skill3.Visible = True
    End Sub
    Sub toGame()
        initGame()
        pause.Visible = False
        skill1.Visible = False
        skill2.Visible = False
        skill3.Visible = False
        Me.Focus()
        pause.Visible = True
    End Sub
    Sub toPause()
        pause.Visible = False
        game_scene = "pause"
        continueButton.Visible = True
        replay.Visible = True
        main.Visible = True
        exitButton.Visible = True
    End Sub
    Sub toEnd()
        continueButton.Visible = False
        main.Visible = True
        replay.Visible = True
        exitButton.Visible = True
        game_scene = "end"
    End Sub
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        init()
    End Sub
    Sub init()
        initForm()
        initButton(sound, -2)
        initButton(setFly, 0)
        initButton(setSkill, -1)
        initButton(continueButton, -1)
        initButton(playButton, 0)
        initButton(optionButton, 1)
        initButton(exitButton, 2)
        initButton(replay, 0)
        initButton(main, 1)
        initSkillButton(skill1, 0)
        initSkillButton(skill2, 1)
        initSkillButton(skill3, 2)
        initPauseButton()
        initTitle()
        initScoreboard()
        initLine()
        initCloud()
        initGame()
        toMain()
    End Sub
    Private Sub initForm()
        sz.Height = 900
        sz.Width = 1500
        Me.Size = sz
        loca.X = 0
        loca.Y = 0
        Me.Location = loca
    End Sub
    Sub initButton(button As Button, y As Integer)
        sz.Height = 75
        sz.Width = 200
        button.Size = sz
        loca.X = 600
        loca.Y = 400 + y * 75
        button.Location = loca
        button.Visible = False
    End Sub
    Sub initSkillButton(button As Button, x As Integer)
        sz.Height = 300
        sz.Width = 200
        button.Size = sz
        loca.X = 200 + x * 400
        loca.Y = 400
        button.Location = loca
        button.Visible = False
    End Sub
    Sub initPauseButton()
        sz.Height = 100
        sz.Width = 100
        pause.Size = sz
        loca.X = 1325
        loca.Y = 25
        pause.Location = loca
        pause.Visible = False
    End Sub
    Sub initTitle()
        sz.Height = 200
        sz.Width = 754
        title.Size = sz
        loca.X = 350
        loca.Y = 100
        title.Location = loca
    End Sub
    Sub initScoreboard()
        sz.Height = 150
        sz.Width = 200
        Scoreboard.Size = sz
        loca.X = 25
        loca.Y = 25
        Scoreboard.Location = loca
    End Sub
    Sub initLine()
        sz.Width = 2000
        sz.Height = 3
        line1.Size = sz
        line2.Size = sz
        loca.X = -100
        loca.Y = 250
        line1.Location = loca
        loca.Y = 600
        line2.Location = loca
    End Sub
    Sub initCloud()
        sz.Height = 200
        sz.Width = 300
        cloud.Size = sz
        loca.X = 25
        loca.Y = 25
        cloud.Location = loca
    End Sub
    Sub initGame()
        initBird()
        initPipe(pipe11, pipe12, 0)
        initPipe(pipe21, pipe22, 600)
        initPipe(pipe31, pipe32, 1200)
        initBackground(background1, 0)
        initBackground(background2, 1)
        initBackground(background3, 2)
        initBackground(background4, 3)
        initAttribute()
    End Sub
    Sub initBird()
        sz.Height = 75
        sz.Width = 100
        Bird.Size = sz
        protection.Size = sz
        loca.X = 450
        loca.Y = 450
        Bird.Location = loca
    End Sub
    Sub initPipe(pipe1 As Label, pipe2 As Label, x As Integer)
        Randomize()
        sz.Width = 200
        sz.Height = 1000
        pipe1.Size = sz
        pipe2.Size = sz
        loca.X = 1800 + x
        loca.Y = -350 - Rnd() * 600
        pipe1.Location = loca
        loca.Y = pipe1.Location.Y + Rnd() * 100 + 1150
        pipe2.Location = loca
    End Sub
    Sub initBackground(background As Label, x As Integer)
        sz.Width = 523
        sz.Height = 140
        background.Size = sz
        loca.X = x * 520
        loca.Y = 800
        background.Location = loca
    End Sub
    Sub initAttribute()
        game_scene = "game"
        bird_v = -15
        bird_a = 1.5
        score = 0
        skill_time = 0
        protection.Visible = False
        If skill <> 1 Then
            line1.Visible = False
            line2.Visible = False
        End If
        health = 3
        If skill = 3 Then
            health = 6
        End If
        Dim x As Integer
        Scoreboard.Text = "分数:" + Str(score) + vbCrLf + "生命:" + Str(health) + vbCrLf + "技能:" + Str(x)
    End Sub
End Class
