<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form 重写 Dispose，以清理组件列表。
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

    'Windows 窗体设计器所必需的
    Private components As System.ComponentModel.IContainer

    '注意: 以下过程是 Windows 窗体设计器所必需的
    '可以使用 Windows 窗体设计器修改它。  
    '不要使用代码编辑器修改它。
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        Me.Bird = New System.Windows.Forms.Label()
        Me.cloud = New System.Windows.Forms.Label()
        Me.title = New System.Windows.Forms.Label()
        Me.background4 = New System.Windows.Forms.Label()
        Me.background3 = New System.Windows.Forms.Label()
        Me.background2 = New System.Windows.Forms.Label()
        Me.background1 = New System.Windows.Forms.Label()
        Me.Scoreboard = New System.Windows.Forms.Label()
        Me.protection = New System.Windows.Forms.Label()
        Me.line2 = New System.Windows.Forms.Label()
        Me.line1 = New System.Windows.Forms.Label()
        Me.pipe32 = New System.Windows.Forms.Label()
        Me.pipe31 = New System.Windows.Forms.Label()
        Me.pipe22 = New System.Windows.Forms.Label()
        Me.pipe21 = New System.Windows.Forms.Label()
        Me.pipe12 = New System.Windows.Forms.Label()
        Me.pipe11 = New System.Windows.Forms.Label()
        Me.playButton = New System.Windows.Forms.Button()
        Me.skill3 = New System.Windows.Forms.Button()
        Me.replay = New System.Windows.Forms.Button()
        Me.continueButton = New System.Windows.Forms.Button()
        Me.setFly = New System.Windows.Forms.Button()
        Me.sound = New System.Windows.Forms.Button()
        Me.optionButton = New System.Windows.Forms.Button()
        Me.exitButton = New System.Windows.Forms.Button()
        Me.main = New System.Windows.Forms.Button()
        Me.pause = New System.Windows.Forms.Button()
        Me.skill2 = New System.Windows.Forms.Button()
        Me.skill1 = New System.Windows.Forms.Button()
        Me.Timer = New System.Windows.Forms.Timer(Me.components)
        Me.setSkill = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'Bird
        '
        Me.Bird.BackColor = System.Drawing.Color.Transparent
        Me.Bird.Image = Global.Flappy_bird.My.Resources.Resources.bird
        Me.Bird.Location = New System.Drawing.Point(22, 9)
        Me.Bird.Name = "Bird"
        Me.Bird.Size = New System.Drawing.Size(137, 137)
        Me.Bird.TabIndex = 0
        '
        'cloud
        '
        Me.cloud.BackColor = System.Drawing.Color.Transparent
        Me.cloud.Image = Global.Flappy_bird.My.Resources.Resources.cloud
        Me.cloud.Location = New System.Drawing.Point(976, 165)
        Me.cloud.Name = "cloud"
        Me.cloud.Size = New System.Drawing.Size(137, 137)
        Me.cloud.TabIndex = 1
        '
        'title
        '
        Me.title.BackColor = System.Drawing.Color.Transparent
        Me.title.Image = Global.Flappy_bird.My.Resources.Resources.title
        Me.title.Location = New System.Drawing.Point(816, 165)
        Me.title.Name = "title"
        Me.title.Size = New System.Drawing.Size(137, 137)
        Me.title.TabIndex = 2
        '
        'background4
        '
        Me.background4.BackColor = System.Drawing.Color.Transparent
        Me.background4.Image = Global.Flappy_bird.My.Resources.Resources.ground
        Me.background4.Location = New System.Drawing.Point(659, 165)
        Me.background4.Name = "background4"
        Me.background4.Size = New System.Drawing.Size(137, 137)
        Me.background4.TabIndex = 3
        '
        'background3
        '
        Me.background3.BackColor = System.Drawing.Color.Transparent
        Me.background3.Image = Global.Flappy_bird.My.Resources.Resources.ground
        Me.background3.Location = New System.Drawing.Point(497, 165)
        Me.background3.Name = "background3"
        Me.background3.Size = New System.Drawing.Size(137, 137)
        Me.background3.TabIndex = 4
        '
        'background2
        '
        Me.background2.BackColor = System.Drawing.Color.Transparent
        Me.background2.Image = Global.Flappy_bird.My.Resources.Resources.ground
        Me.background2.Location = New System.Drawing.Point(341, 165)
        Me.background2.Name = "background2"
        Me.background2.Size = New System.Drawing.Size(137, 137)
        Me.background2.TabIndex = 5
        '
        'background1
        '
        Me.background1.BackColor = System.Drawing.Color.Transparent
        Me.background1.Image = Global.Flappy_bird.My.Resources.Resources.ground
        Me.background1.Location = New System.Drawing.Point(182, 165)
        Me.background1.Name = "background1"
        Me.background1.Size = New System.Drawing.Size(137, 137)
        Me.background1.TabIndex = 6
        '
        'Scoreboard
        '
        Me.Scoreboard.BackColor = System.Drawing.Color.SandyBrown
        Me.Scoreboard.Font = New System.Drawing.Font("宋体", 30.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(134, Byte))
        Me.Scoreboard.Location = New System.Drawing.Point(22, 317)
        Me.Scoreboard.Name = "Scoreboard"
        Me.Scoreboard.Size = New System.Drawing.Size(137, 137)
        Me.Scoreboard.TabIndex = 7
        '
        'protection
        '
        Me.protection.BackColor = System.Drawing.Color.Transparent
        Me.protection.Image = Global.Flappy_bird.My.Resources.Resources.flappy_bird
        Me.protection.Location = New System.Drawing.Point(22, 165)
        Me.protection.Name = "protection"
        Me.protection.Size = New System.Drawing.Size(137, 137)
        Me.protection.TabIndex = 8
        '
        'line2
        '
        Me.line2.BackColor = System.Drawing.Color.Black
        Me.line2.Location = New System.Drawing.Point(341, 317)
        Me.line2.Name = "line2"
        Me.line2.Size = New System.Drawing.Size(137, 137)
        Me.line2.TabIndex = 9
        '
        'line1
        '
        Me.line1.BackColor = System.Drawing.Color.Black
        Me.line1.Location = New System.Drawing.Point(182, 317)
        Me.line1.Name = "line1"
        Me.line1.Size = New System.Drawing.Size(137, 137)
        Me.line1.TabIndex = 10
        '
        'pipe32
        '
        Me.pipe32.BackColor = System.Drawing.Color.Transparent
        Me.pipe32.Image = Global.Flappy_bird.My.Resources.Resources.pipe
        Me.pipe32.Location = New System.Drawing.Point(976, 9)
        Me.pipe32.Name = "pipe32"
        Me.pipe32.Size = New System.Drawing.Size(137, 137)
        Me.pipe32.TabIndex = 11
        '
        'pipe31
        '
        Me.pipe31.BackColor = System.Drawing.Color.Transparent
        Me.pipe31.Image = Global.Flappy_bird.My.Resources.Resources.pipe_reserve
        Me.pipe31.Location = New System.Drawing.Point(816, 9)
        Me.pipe31.Name = "pipe31"
        Me.pipe31.Size = New System.Drawing.Size(137, 137)
        Me.pipe31.TabIndex = 12
        '
        'pipe22
        '
        Me.pipe22.BackColor = System.Drawing.Color.Transparent
        Me.pipe22.Image = Global.Flappy_bird.My.Resources.Resources.pipe
        Me.pipe22.Location = New System.Drawing.Point(659, 9)
        Me.pipe22.Name = "pipe22"
        Me.pipe22.Size = New System.Drawing.Size(137, 137)
        Me.pipe22.TabIndex = 13
        '
        'pipe21
        '
        Me.pipe21.BackColor = System.Drawing.Color.Transparent
        Me.pipe21.Image = Global.Flappy_bird.My.Resources.Resources.pipe_reserve
        Me.pipe21.Location = New System.Drawing.Point(506, 9)
        Me.pipe21.Name = "pipe21"
        Me.pipe21.Size = New System.Drawing.Size(137, 137)
        Me.pipe21.TabIndex = 14
        '
        'pipe12
        '
        Me.pipe12.BackColor = System.Drawing.Color.Transparent
        Me.pipe12.Image = Global.Flappy_bird.My.Resources.Resources.pipe
        Me.pipe12.Location = New System.Drawing.Point(341, 9)
        Me.pipe12.Name = "pipe12"
        Me.pipe12.Size = New System.Drawing.Size(137, 137)
        Me.pipe12.TabIndex = 15
        '
        'pipe11
        '
        Me.pipe11.BackColor = System.Drawing.Color.Transparent
        Me.pipe11.Image = Global.Flappy_bird.My.Resources.Resources.pipe_reserve
        Me.pipe11.Location = New System.Drawing.Point(182, 9)
        Me.pipe11.Name = "pipe11"
        Me.pipe11.Size = New System.Drawing.Size(137, 137)
        Me.pipe11.TabIndex = 16
        '
        'playButton
        '
        Me.playButton.Font = New System.Drawing.Font("宋体", 25.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(134, Byte))
        Me.playButton.Location = New System.Drawing.Point(26, 796)
        Me.playButton.Name = "playButton"
        Me.playButton.Size = New System.Drawing.Size(168, 103)
        Me.playButton.TabIndex = 17
        Me.playButton.Text = "开始游戏"
        Me.playButton.UseVisualStyleBackColor = True
        '
        'skill3
        '
        Me.skill3.Font = New System.Drawing.Font("宋体", 15.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(134, Byte))
        Me.skill3.Location = New System.Drawing.Point(933, 675)
        Me.skill3.Name = "skill3"
        Me.skill3.Size = New System.Drawing.Size(168, 103)
        Me.skill3.TabIndex = 18
        Me.skill3.Text = "技能3" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "获得双倍生命值"
        Me.skill3.UseVisualStyleBackColor = True
        '
        'replay
        '
        Me.replay.Font = New System.Drawing.Font("宋体", 25.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(134, Byte))
        Me.replay.Location = New System.Drawing.Point(384, 675)
        Me.replay.Name = "replay"
        Me.replay.Size = New System.Drawing.Size(168, 103)
        Me.replay.TabIndex = 19
        Me.replay.Text = "重新开始"
        Me.replay.UseVisualStyleBackColor = True
        '
        'continueButton
        '
        Me.continueButton.Font = New System.Drawing.Font("宋体", 25.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(134, Byte))
        Me.continueButton.Location = New System.Drawing.Point(204, 675)
        Me.continueButton.Name = "continueButton"
        Me.continueButton.Size = New System.Drawing.Size(168, 103)
        Me.continueButton.TabIndex = 20
        Me.continueButton.Text = "继续"
        Me.continueButton.UseVisualStyleBackColor = True
        '
        'setFly
        '
        Me.setFly.Font = New System.Drawing.Font("宋体", 25.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(134, Byte))
        Me.setFly.Location = New System.Drawing.Point(26, 675)
        Me.setFly.Name = "setFly"
        Me.setFly.Size = New System.Drawing.Size(168, 103)
        Me.setFly.TabIndex = 21
        Me.setFly.Text = "设置飞行键"
        Me.setFly.UseVisualStyleBackColor = True
        '
        'sound
        '
        Me.sound.Font = New System.Drawing.Font("宋体", 25.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(134, Byte))
        Me.sound.Location = New System.Drawing.Point(923, 796)
        Me.sound.Name = "sound"
        Me.sound.Size = New System.Drawing.Size(168, 103)
        Me.sound.TabIndex = 22
        Me.sound.Text = "音效：开启"
        Me.sound.UseVisualStyleBackColor = True
        '
        'optionButton
        '
        Me.optionButton.Font = New System.Drawing.Font("宋体", 25.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(134, Byte))
        Me.optionButton.Location = New System.Drawing.Point(746, 796)
        Me.optionButton.Name = "optionButton"
        Me.optionButton.Size = New System.Drawing.Size(168, 103)
        Me.optionButton.TabIndex = 23
        Me.optionButton.Text = "设置"
        Me.optionButton.UseVisualStyleBackColor = True
        '
        'exitButton
        '
        Me.exitButton.Font = New System.Drawing.Font("宋体", 25.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(134, Byte))
        Me.exitButton.Location = New System.Drawing.Point(568, 796)
        Me.exitButton.Name = "exitButton"
        Me.exitButton.Size = New System.Drawing.Size(168, 103)
        Me.exitButton.TabIndex = 24
        Me.exitButton.Text = "退出"
        Me.exitButton.UseVisualStyleBackColor = True
        '
        'main
        '
        Me.main.Font = New System.Drawing.Font("宋体", 25.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(134, Byte))
        Me.main.Location = New System.Drawing.Point(379, 796)
        Me.main.Name = "main"
        Me.main.Size = New System.Drawing.Size(168, 103)
        Me.main.TabIndex = 25
        Me.main.Text = "回到主界面"
        Me.main.UseVisualStyleBackColor = True
        '
        'pause
        '
        Me.pause.Font = New System.Drawing.Font("宋体", 25.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(134, Byte))
        Me.pause.Location = New System.Drawing.Point(200, 796)
        Me.pause.Name = "pause"
        Me.pause.Size = New System.Drawing.Size(168, 103)
        Me.pause.TabIndex = 26
        Me.pause.Text = "||"
        Me.pause.UseVisualStyleBackColor = True
        '
        'skill2
        '
        Me.skill2.Font = New System.Drawing.Font("宋体", 15.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(134, Byte))
        Me.skill2.Location = New System.Drawing.Point(746, 675)
        Me.skill2.Name = "skill2"
        Me.skill2.Size = New System.Drawing.Size(168, 103)
        Me.skill2.TabIndex = 27
        Me.skill2.Text = "技能2" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "点击D键可以获得2s的保护" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "冷却时间30s"
        Me.skill2.UseVisualStyleBackColor = True
        '
        'skill1
        '
        Me.skill1.Font = New System.Drawing.Font("宋体", 15.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(134, Byte))
        Me.skill1.Location = New System.Drawing.Point(568, 675)
        Me.skill1.Name = "skill1"
        Me.skill1.Size = New System.Drawing.Size(168, 103)
        Me.skill1.TabIndex = 28
        Me.skill1.Text = "技能1" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "在黑线之外点击D键可以闪现到另一端" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "冷却时间5s"
        Me.skill1.UseVisualStyleBackColor = True
        '
        'Timer
        '
        Me.Timer.Enabled = True
        Me.Timer.Interval = 33
        '
        'setSkill
        '
        Me.setSkill.Font = New System.Drawing.Font("宋体", 25.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(134, Byte))
        Me.setSkill.Location = New System.Drawing.Point(1097, 796)
        Me.setSkill.Name = "setSkill"
        Me.setSkill.Size = New System.Drawing.Size(168, 103)
        Me.setSkill.TabIndex = 29
        Me.setSkill.Text = "设置技能键"
        Me.setSkill.UseVisualStyleBackColor = True
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(12.0!, 24.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.DeepSkyBlue
        Me.ClientSize = New System.Drawing.Size(1227, 911)
        Me.Controls.Add(Me.setSkill)
        Me.Controls.Add(Me.skill1)
        Me.Controls.Add(Me.skill2)
        Me.Controls.Add(Me.pause)
        Me.Controls.Add(Me.main)
        Me.Controls.Add(Me.exitButton)
        Me.Controls.Add(Me.optionButton)
        Me.Controls.Add(Me.sound)
        Me.Controls.Add(Me.setFly)
        Me.Controls.Add(Me.continueButton)
        Me.Controls.Add(Me.replay)
        Me.Controls.Add(Me.skill3)
        Me.Controls.Add(Me.playButton)
        Me.Controls.Add(Me.title)
        Me.Controls.Add(Me.line2)
        Me.Controls.Add(Me.line1)
        Me.Controls.Add(Me.Scoreboard)
        Me.Controls.Add(Me.background4)
        Me.Controls.Add(Me.background3)
        Me.Controls.Add(Me.background2)
        Me.Controls.Add(Me.background1)
        Me.Controls.Add(Me.pipe32)
        Me.Controls.Add(Me.pipe31)
        Me.Controls.Add(Me.pipe22)
        Me.Controls.Add(Me.pipe21)
        Me.Controls.Add(Me.pipe12)
        Me.Controls.Add(Me.pipe11)
        Me.Controls.Add(Me.protection)
        Me.Controls.Add(Me.Bird)
        Me.Controls.Add(Me.cloud)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "Form1"
        Me.Text = "Flappy bird"
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents Bird As Label
    Friend WithEvents cloud As Label
    Friend WithEvents title As Label
    Friend WithEvents background4 As Label
    Friend WithEvents background3 As Label
    Friend WithEvents background2 As Label
    Friend WithEvents background1 As Label
    Friend WithEvents Scoreboard As Label
    Friend WithEvents protection As Label
    Friend WithEvents line2 As Label
    Friend WithEvents line1 As Label
    Friend WithEvents pipe32 As Label
    Friend WithEvents pipe31 As Label
    Friend WithEvents pipe22 As Label
    Friend WithEvents pipe21 As Label
    Friend WithEvents pipe12 As Label
    Friend WithEvents pipe11 As Label
    Friend WithEvents playButton As Button
    Friend WithEvents skill3 As Button
    Friend WithEvents replay As Button
    Friend WithEvents continueButton As Button
    Friend WithEvents setFly As Button
    Friend WithEvents sound As Button
    Friend WithEvents optionButton As Button
    Friend WithEvents exitButton As Button
    Friend WithEvents main As Button
    Friend WithEvents pause As Button
    Friend WithEvents skill2 As Button
    Friend WithEvents skill1 As Button
    Friend WithEvents Timer As Timer
    Friend WithEvents setSkill As Button
End Class
