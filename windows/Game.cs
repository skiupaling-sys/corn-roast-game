using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace CornGame
{
    class Corn
    {
        public float X, Y, VY;
        public int Mode; // 0=下落 1=整根烧(加速下落)
    }

    class Pigeon
    {
        public float X, Y, VX;
        public bool Fleeing;
    }

    class Particle
    {
        public float X, Y, VX, VY;
        public int Life, Kind; // 0=爆米花 1=灰 2=火星 3=眼泪
    }

    class Btn
    {
        public RectangleF Rect;
        public string Text;
        public Action Act;
        public bool Selected;
    }

    // 自制合成音效：程序内生成 WAV，不再使用 Windows 系统提示音
    static class Sfx
    {
        const int Rate = 22050;
        static Dictionary<string, System.Media.SoundPlayer> players = new Dictionary<string, System.Media.SoundPlayer>();
        static Random rng = new Random(7);

        static Sfx()
        {
            players["pop"] = Mk(Pop());
            players["smack"] = Mk(Smack());
            players["burn"] = Mk(Burn());
            players["whoosh"] = Mk(Whoosh());
            players["flap"] = Mk(Flap());
            players["bad"] = Mk(Bad());
            players["jingle"] = Mk(Jingle());
        }

        public static void Play(string name)
        {
            System.Media.SoundPlayer p;
            if (players.TryGetValue(name, out p))
            {
                try { p.Play(); }
                catch { }
            }
        }

        static System.Media.SoundPlayer Mk(float[] s)
        {
            System.IO.MemoryStream ms = new System.IO.MemoryStream(ToWav(s));
            System.Media.SoundPlayer sp = new System.Media.SoundPlayer(ms);
            try { sp.Load(); }
            catch { }
            return sp;
        }

        static byte[] ToWav(float[] s)
        {
            int n = s.Length;
            byte[] b = new byte[44 + n * 2];
            WriteAscii(b, 0, "RIFF");
            WriteInt(b, 4, 36 + n * 2);
            WriteAscii(b, 8, "WAVE");
            WriteAscii(b, 12, "fmt ");
            WriteInt(b, 16, 16);
            WriteShort(b, 20, 1);
            WriteShort(b, 22, 1);
            WriteInt(b, 24, Rate);
            WriteInt(b, 28, Rate * 2);
            WriteShort(b, 32, 2);
            WriteShort(b, 34, 16);
            WriteAscii(b, 36, "data");
            WriteInt(b, 40, n * 2);
            for (int i = 0; i < n; i++)
            {
                float v = s[i];
                if (v > 1f) v = 1f;
                if (v < -1f) v = -1f;
                short q = (short)(v * 32000);
                b[44 + i * 2] = (byte)(q & 0xff);
                b[45 + i * 2] = (byte)((q >> 8) & 0xff);
            }
            return b;
        }

        static void WriteAscii(byte[] b, int o, string s) { for (int i = 0; i < s.Length; i++) b[o + i] = (byte)s[i]; }
        static void WriteInt(byte[] b, int o, int v) { b[o] = (byte)v; b[o + 1] = (byte)(v >> 8); b[o + 2] = (byte)(v >> 16); b[o + 3] = (byte)(v >> 24); }
        static void WriteShort(byte[] b, int o, int v) { b[o] = (byte)v; b[o + 1] = (byte)(v >> 8); }
        static int N(double sec) { return (int)(Rate * sec); }

        // 爆米花“啵”：短噪声 + 降调脆响
        static float[] Pop()
        {
            int n = N(0.11); float[] s = new float[n];
            for (int i = 0; i < n; i++)
            {
                double t = (double)i / Rate;
                double noise = rng.NextDouble() * 2 - 1;
                double ping = Math.Sin(2 * Math.PI * (760 - 420 * t) * t);
                s[i] = (float)(noise * Math.Exp(-t * 95) * 0.55 + ping * Math.Exp(-t * 42) * 0.75);
            }
            return s;
        }

        // 打屁股“啪”：低频闷响 + 拍打噪声
        static float[] Smack()
        {
            int n = N(0.15); float[] s = new float[n]; double lp = 0;
            for (int i = 0; i < n; i++)
            {
                double t = (double)i / Rate;
                double noise = rng.NextDouble() * 2 - 1;
                lp += 0.28 * (noise - lp);
                s[i] = (float)(lp * Math.Exp(-t * 38) * 1.3 + Math.Sin(2 * Math.PI * 135 * t) * Math.Exp(-t * 32) * 0.5);
            }
            return s;
        }

        // 烧焦“噼啪”：带随机火星爆裂的噪声
        static float[] Burn()
        {
            int n = N(0.42); float[] s = new float[n]; double spike = 0;
            for (int i = 0; i < n; i++)
            {
                double t = (double)i / Rate;
                double env = Math.Sin(Math.PI * t / 0.42);
                double noise = rng.NextDouble() * 2 - 1;
                if (rng.NextDouble() < 0.015) spike = 0.9;
                spike *= 0.72;
                s[i] = (float)((noise * 0.22 + spike) * env * 0.8);
            }
            return s;
        }

        // 丢进火堆“呼——”：下滑音 + 风声
        static float[] Whoosh()
        {
            int n = N(0.55); float[] s = new float[n];
            for (int i = 0; i < n; i++)
            {
                double t = (double)i / Rate;
                double env = Math.Sin(Math.PI * t / 0.55);
                double noise = rng.NextDouble() * 2 - 1;
                double tone = Math.Sin(2 * Math.PI * (520 - 640 * t) * t);
                s[i] = (float)((tone * 0.4 + noise * 0.3) * env);
            }
            return s;
        }

        // 赶鸽子“扑棱”：翅膀扑动噪声 + 小叫声
        static float[] Flap()
        {
            int n = N(0.24); float[] s = new float[n];
            for (int i = 0; i < n; i++)
            {
                double t = (double)i / Rate;
                double puff = Math.Sin(2 * Math.PI * 17 * t) > 0 ? 1.0 : 0.15;
                double noise = rng.NextDouble() * 2 - 1;
                double chirp = Math.Sin(2 * Math.PI * (1250 + 1100 * t) * t);
                s[i] = (float)(noise * puff * Math.Exp(-t * 9) * 0.6 + chirp * Math.Exp(-t * 11) * 0.22);
            }
            return s;
        }

        // 坏结局“哇——哇——”：两声下行低音
        static float[] Bad()
        {
            int n = N(0.5); float[] s = new float[n];
            for (int i = 0; i < n; i++)
            {
                double t = (double)i / Rate;
                double f = t < 0.24 ? 196 : 147;
                double lt = t < 0.24 ? t : t - 0.24;
                double tone = Math.Sin(2 * Math.PI * f * t) * 0.5 + Math.Sign(Math.Sin(2 * Math.PI * f * t)) * 0.18;
                s[i] = (float)(tone * Math.Exp(-lt * 7) * 0.7);
            }
            return s;
        }

        // 召唤朋友“叮咚叮咚”：上行琶音
        static float[] Jingle()
        {
            int n = N(0.75); float[] s = new float[n];
            double[] freq = { 523.25, 659.25, 783.99, 1046.5 };
            for (int i = 0; i < n; i++)
            {
                double t = (double)i / Rate; double v = 0;
                for (int k = 0; k < 4; k++)
                {
                    double st = k * 0.14;
                    if (t >= st) v += Math.Sin(2 * Math.PI * freq[k] * (t - st)) * Math.Exp(-(t - st) * 9) * 0.32;
                }
                s[i] = (float)v;
            }
            return s;
        }
    }

    class GameForm : Form
    {
        const int LW = 900, LH = 640; // 逻辑画布尺寸

        Timer timer;
        Random rng = new Random();
        List<Corn> corns = new List<Corn>();
        List<Pigeon> pigeons = new List<Pigeon>();
        List<Particle> parts = new List<Particle>();

        int phase = 0; // 0主菜单 1游戏中 2结算 3设置 4坏结局动画 5好结局动画
        int tick = 0;
        float timeLeft = 60f;
        int popcorn = 0, charred = 0, saved = 0, stolen = 0;
        string msg = "";
        int msgTicks = 0;

        int endingType = 0; // 0正常 1打屁股 2丢火堆 3朋友的力量
        int animTick = 0;

        // 设置项
        int difficulty = 1;
        int durationIdx = 1;
        bool soundOn = true;
        bool fullscreen = true;
        bool night = false;
        float[] durations = { 30f, 60f, 90f };
        string[] diffNames = { "简单", "普通", "困难" };

        Font fTitle, fBig, fMid, fSmall;

        // ===== 自定义字体：站酷小薇（内嵌资源子集），缺字自动回退系统字体 =====
        static System.Drawing.Text.PrivateFontCollection pfc;
        static FontFamily gameFamily;
        const string FallbackChars = "·①②☰✨🔥📱";

        static void InitFont()
        {
            try
            {
                System.Reflection.Assembly asm = System.Reflection.Assembly.GetExecutingAssembly();
                using (System.IO.Stream st = asm.GetManifestResourceStream("CornFont.ttf"))
                {
                    if (st == null) return;
                    byte[] data = new byte[st.Length];
                    int off = 0;
                    while (off < data.Length)
                    {
                        int r = st.Read(data, off, data.Length - off);
                        if (r <= 0) break;
                        off += r;
                    }
                    IntPtr ptr = System.Runtime.InteropServices.Marshal.AllocHGlobal(data.Length);
                    System.Runtime.InteropServices.Marshal.Copy(data, 0, ptr, data.Length);
                    pfc = new System.Drawing.Text.PrivateFontCollection();
                    pfc.AddMemoryFont(ptr, data.Length);
                    if (pfc.Families.Length > 0) gameFamily = pfc.Families[0];
                    // ptr 常驻进程生命周期，不释放
                }
            }
            catch { gameFamily = null; }
        }

        static Font MakeFont(float size, FontStyle style)
        {
            if (gameFamily != null)
            {
                try { return new Font(gameFamily, size, style); }
                catch { }
            }
            return new Font("Microsoft YaHei", size, style);
        }

        string[] peelQuotes = { "砰！爆米花出炉 +1", "这才是正经爆米花！", "爷爷：这粒儿爆得真欢！" };
        string[] burnQuotes = { "爷爷：整根烧，好玩！", "哎呀，全烧焦啦！", "爷爷：糊了糊了，哈哈哈" };

        public GameForm()
        {
            Text = "烧玉米小游戏 · 爷爷的玉米地";
            ClientSize = new Size(LW, LH);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);

            InitFont();
            fTitle = MakeFont(30, FontStyle.Bold);
            fBig = MakeFont(16, FontStyle.Bold);
            fMid = MakeFont(13, FontStyle.Regular);
            fSmall = MakeFont(11, FontStyle.Regular);

            timer = new Timer();
            timer.Interval = 30;
            timer.Tick += delegate { Step(); Invalidate(); };
            timer.Start();

            ApplyDisplay();
        }

        int FireTop { get { return LH - 110; } }
        float TotalTime { get { return durations[Math.Min(durationIdx, 2)]; } }
        bool Endless { get { return durationIdx == 3; } }

        void ApplyDisplay()
        {
            if (fullscreen)
            {
                FormBorderStyle = FormBorderStyle.None;
                WindowState = FormWindowState.Maximized;
            }
            else
            {
                WindowState = FormWindowState.Normal;
                FormBorderStyle = FormBorderStyle.FixedSingle;
                ClientSize = new Size(LW, LH);
                CenterToScreen();
            }
            Invalidate();
        }

        PointF ToLogical(Point p)
        {
            float s = Math.Min(ClientSize.Width / (float)LW, ClientSize.Height / (float)LH);
            float ox = (ClientSize.Width - LW * s) / 2f;
            float oy = (ClientSize.Height - LH * s) / 2f;
            return new PointF((p.X - ox) / s, (p.Y - oy) / s);
        }

        void Say(string s) { msg = s; msgTicks = 90; }

        void PlaySound(string name)
        {
            if (soundOn) Sfx.Play(name);
        }

        void Reset()
        {
            corns.Clear(); pigeons.Clear(); parts.Clear();
            popcorn = 0; charred = 0; saved = 0; stolen = 0;
            timeLeft = Endless ? 0f : TotalTime; tick = 0; msg = ""; msgTicks = 0;
            endingType = 0; animTick = 0;
            phase = 1;
        }

        void EndRound()
        {
            if (popcorn == 0 && stolen == 0 && charred > 0) endingType = 2;
            else if (popcorn == 0) endingType = 1;
            else endingType = 0;
            animTick = 0;
            if (endingType > 0)
            {
                phase = 4;
                PlaySound("bad");
            }
            else phase = 2;
        }

        void Burst(float x, float y, int kind, int n)
        {
            for (int i = 0; i < n; i++)
            {
                Particle p = new Particle();
                p.X = x; p.Y = y;
                p.VX = (float)(rng.NextDouble() * 6 - 3);
                p.VY = (float)(rng.NextDouble() * -5 - 1);
                p.Kind = kind;
                p.Life = 30 + rng.Next(20);
                parts.Add(p);
            }
        }

        void Step()
        {
            tick++;
            if (msgTicks > 0) msgTicks--;

            for (int i = parts.Count - 1; i >= 0; i--)
            {
                Particle p = parts[i];
                p.X += p.VX; p.Y += p.VY;
                if (p.Kind == 0) p.VY += 0.15f;
                else if (p.Kind == 1) p.VY -= 0.03f;
                else if (p.Kind == 3) p.VY += 0.2f;
                else p.VY += 0.08f;
                p.Life--;
                if (p.Life <= 0) parts.RemoveAt(i);
            }

            if (phase == 4)
            {
                animTick++;
                if (endingType == 1)
                {
                    if (animTick % 8 == 0) Burst(514, 435, 3, 2);
                    if (animTick % 25 == 12)
                    {
                        Burst(455, 438, 2, 5);
                        PlaySound("smack");
                    }
                    if (animTick > 210) phase = 2;
                }
                else
                {
                    if (animTick > 90 && animTick % 5 == 0)
                    {
                        Burst(590 + rng.Next(30), FireTop + 15, 1, 2);
                        Burst(590 + rng.Next(30), FireTop + 15, 2, 2);
                    }
                    if (animTick == 90) PlaySound("whoosh");
                    if (animTick > 230) phase = 2;
                }
                return;
            }

            if (phase == 5)
            {
                animTick++;
                for (int k = 0; k < 2 && corns.Count > 0; k++)
                {
                    Corn c = corns[0];
                    Burst(c.X, c.Y, 0, 6);
                    corns.RemoveAt(0);
                }
                foreach (Pigeon p in pigeons) { p.X += p.VX; p.Y -= 1.5f; }
                if (animTick >= 100) { endingType = 3; phase = 2; }
                return;
            }

            if (phase != 1) return;

            if (!Endless)
            {
                timeLeft -= 0.03f;
                if (timeLeft <= 0) { timeLeft = 0; EndRound(); return; }
            }

            int baseInterval = difficulty == 0 ? 60 : difficulty == 1 ? 45 : 30;
            int minInterval = difficulty == 0 ? 35 : difficulty == 1 ? 20 : 14;
            float speedMul = difficulty == 0 ? 0.8f : difficulty == 1 ? 1.0f : 1.3f;
            int pigeonEvery = difficulty == 0 ? 220 : difficulty == 1 ? 160 : 120;

            float elapsed = Endless ? tick * 0.03f : (TotalTime - timeLeft);
            int interval = Math.Max(minInterval, baseInterval - (int)(elapsed / 2));
            if (tick % interval == 0)
            {
                Corn c = new Corn();
                c.X = 60 + rng.Next(LW - 120);
                c.Y = -40;
                c.VY = (1.2f + (float)rng.NextDouble() * 1.4f) * speedMul;
                corns.Add(c);
            }

            if (tick % pigeonEvery == pigeonEvery / 2)
            {
                Pigeon p = new Pigeon();
                bool fromLeft = rng.Next(2) == 0;
                p.X = fromLeft ? -50 : LW + 50;
                p.VX = (fromLeft ? 1 : -1) * (2.2f + (float)rng.NextDouble() * 1.4f) * speedMul;
                p.Y = 80 + rng.Next(280);
                pigeons.Add(p);
            }

            for (int i = corns.Count - 1; i >= 0; i--)
            {
                Corn c = corns[i];
                c.Y += c.VY;
                if (c.Y >= FireTop - 10)
                {
                    charred++;
                    Burst(c.X, FireTop - 10, 1, 6);
                    Burst(c.X, FireTop - 10, 2, 5);
                    PlaySound("burn");
                    if (c.Mode == 1) Say(burnQuotes[rng.Next(burnQuotes.Length)]);
                    else Say("玉米掉火里，烧成炭啦…（焦炭+1）");
                    corns.RemoveAt(i);
                }
            }

            for (int i = pigeons.Count - 1; i >= 0; i--)
            {
                Pigeon p = pigeons[i];
                p.X += p.VX;
                if (p.Fleeing)
                {
                    p.VX *= 1.04f;
                    p.Y -= 1.5f;
                }
                else
                {
                    for (int j = corns.Count - 1; j >= 0; j--)
                    {
                        Corn c = corns[j];
                        float dx = c.X - p.X, dy = c.Y - p.Y;
                        if (dx * dx + dy * dy < 40 * 40)
                        {
                            corns.RemoveAt(j);
                            stolen++;
                            Say("鸽子把玉米叼走啦！快点它赶跑！");
                            break;
                        }
                    }
                }
                if (p.X < -80 || p.X > LW + 80 || p.Y < -60) pigeons.RemoveAt(i);
            }
        }

        List<Btn> GetButtons()
        {
            List<Btn> list = new List<Btn>();
            if (phase == 0)
            {
                list.Add(new Btn { Rect = new RectangleF(300, 200, 300, 60), Text = "开始游戏", Act = delegate { Reset(); } });
                list.Add(new Btn { Rect = new RectangleF(300, 272, 300, 60), Text = "设置", Act = delegate { phase = 3; } });
                list.Add(new Btn { Rect = new RectangleF(300, 344, 300, 60), Text = "我的b站号", Act = delegate { try { System.Diagnostics.Process.Start("https://space.bilibili.com/3493085388474860?spm_id_from=333.1387.follow.user_card.click"); } catch { } } });
                list.Add(new Btn { Rect = new RectangleF(300, 416, 300, 60), Text = "退出游戏", Act = delegate { Close(); } });
            }
            else if (phase == 3)
            {
                for (int i = 0; i < 3; i++)
                {
                    int idx = i;
                    list.Add(new Btn
                    {
                        Rect = new RectangleF(330 + i * 130, 140, 110, 46),
                        Text = diffNames[i],
                        Selected = difficulty == i,
                        Act = delegate { difficulty = idx; }
                    });
                }
                for (int i = 0; i < 4; i++)
                {
                    int idx = i;
                    list.Add(new Btn
                    {
                        Rect = new RectangleF(330 + i * 130, 205, 110, 46),
                        Text = i < 3 ? (int)durations[i] + " 秒" : "无尽",
                        Selected = durationIdx == i,
                        Act = delegate { durationIdx = idx; }
                    });
                }
                list.Add(new Btn { Rect = new RectangleF(330, 270, 110, 46), Text = "开", Selected = soundOn, Act = delegate { soundOn = true; } });
                list.Add(new Btn { Rect = new RectangleF(460, 270, 110, 46), Text = "关", Selected = !soundOn, Act = delegate { soundOn = false; } });
                list.Add(new Btn { Rect = new RectangleF(330, 335, 110, 46), Text = "全屏", Selected = fullscreen, Act = delegate { fullscreen = true; ApplyDisplay(); } });
                list.Add(new Btn { Rect = new RectangleF(460, 335, 110, 46), Text = "窗口", Selected = !fullscreen, Act = delegate { fullscreen = false; ApplyDisplay(); } });
                list.Add(new Btn { Rect = new RectangleF(330, 400, 110, 46), Text = "开", Selected = night, Act = delegate { night = true; } });
                list.Add(new Btn { Rect = new RectangleF(460, 400, 110, 46), Text = "关", Selected = !night, Act = delegate { night = false; } });
                list.Add(new Btn { Rect = new RectangleF(300, 465, 300, 52), Text = "返回主菜单", Act = delegate { phase = 0; } });
            }
            else if (phase == 2)
            {
                list.Add(new Btn { Rect = new RectangleF(230, 385, 200, 52), Text = "再来一局", Act = delegate { Reset(); } });
                list.Add(new Btn { Rect = new RectangleF(470, 385, 200, 52), Text = "主菜单", Act = delegate { phase = 0; } });
            }
            return list;
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            PointF lp = ToLogical(e.Location);
            float mx = lp.X, my = lp.Y;

            if (phase == 4) { phase = 2; return; }

            if (phase != 1)
            {
                foreach (Btn b in GetButtons())
                    if (b.Rect.Contains(mx, my)) { b.Act(); return; }
                return;
            }

            for (int i = pigeons.Count - 1; i >= 0; i--)
            {
                Pigeon p = pigeons[i];
                float dx = mx - p.X, dy = my - p.Y;
                if (!p.Fleeing && dx * dx + dy * dy < 45 * 45)
                {
                    p.Fleeing = true;
                    p.VX = (p.VX >= 0 ? 1 : -1) * 6f;
                    saved++;
                    PlaySound("flap");
                    Say("去去去！鸽子飞走喽～（护粮+1）");
                    return;
                }
            }

            for (int i = corns.Count - 1; i >= 0; i--)
            {
                Corn c = corns[i];
                float dx = mx - c.X, dy = my - c.Y;
                if (dx * dx + dy * dy < 42 * 42)
                {
                    if (e.Button == MouseButtons.Left)
                    {
                        corns.RemoveAt(i);
                        popcorn++;
                        Burst(c.X, c.Y, 0, 9);
                        PlaySound("pop");
                        Say(peelQuotes[rng.Next(peelQuotes.Length)]);
                    }
                    else if (e.Button == MouseButtons.Right && c.Mode == 0)
                    {
                        c.Mode = 1;
                        c.VY = 9f;
                        Say("整根扔火里烧——爷爷说这样好玩！");
                    }
                    return;
                }
            }
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.KeyCode == Keys.Escape)
            {
                if (phase == 0) Close();
                else phase = 0;
            }
            if (e.KeyCode == Keys.Space && (phase == 0 || phase == 2)) Reset();
            if (e.KeyCode == Keys.F && phase == 1 && Endless && popcorn == 666)
            {
                phase = 5; animTick = 0;
                foreach (Pigeon p in pigeons) { p.Fleeing = true; p.VX = (p.X < LW / 2 ? -1 : 1) * 7f; }
                PlaySound("jingle");
            }
        }

        void DrawButton(Graphics g, Btn b)
        {
            using (GraphicsPath path = RoundRect(b.Rect, 14))
            {
                using (Brush fill = new SolidBrush(b.Selected ? Color.FromArgb(240, 160, 60) : Color.FromArgb(255, 248, 230)))
                    g.FillPath(fill, path);
                using (Pen pen = new Pen(Color.FromArgb(170, 110, 40), 2))
                    g.DrawPath(pen, path);
            }
            using (Brush txt = new SolidBrush(b.Selected ? Color.White : Color.FromArgb(110, 70, 20)))
            {
                SizeF sz = g.MeasureString(b.Text, fBig);
                g.DrawString(b.Text, fBig, txt,
                    b.Rect.X + (b.Rect.Width - sz.Width) / 2,
                    b.Rect.Y + (b.Rect.Height - sz.Height) / 2);
            }
        }

        GraphicsPath RoundRect(RectangleF r, float d)
        {
            GraphicsPath p = new GraphicsPath();
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }

        void DrawCorn(Graphics g, Corn c)
        {
            float x = c.X, y = c.Y;
            using (Brush leaf = new SolidBrush(Color.FromArgb(110, 170, 70)))
            {
                PointF[] l1 = { new PointF(x - 10, y + 20), new PointF(x - 26, y + 2), new PointF(x - 6, y + 6) };
                PointF[] l2 = { new PointF(x + 10, y + 20), new PointF(x + 26, y + 2), new PointF(x + 6, y + 6) };
                g.FillPolygon(leaf, l1);
                g.FillPolygon(leaf, l2);
            }
            Color body = c.Mode == 1 ? Color.FromArgb(230, 150, 40) : Color.FromArgb(250, 210, 80);
            using (Brush b = new SolidBrush(body))
                g.FillEllipse(b, x - 13, y - 24, 26, 48);
            using (Brush k = new SolidBrush(Color.FromArgb(210, 160, 40)))
            {
                for (int r = 0; r < 5; r++)
                    for (int q = 0; q < 3; q++)
                        g.FillEllipse(k, x - 9 + q * 7, y - 19 + r * 9, 4, 5);
            }
            if (c.Mode == 1)
                using (Pen fire = new Pen(Color.OrangeRed, 2))
                    g.DrawEllipse(fire, x - 15, y - 26, 30, 52);
        }

        void DrawPigeon(Graphics g, Pigeon p)
        {
            float x = p.X, y = p.Y;
            using (Brush body = new SolidBrush(Color.FromArgb(150, 155, 165)))
            {
                g.FillEllipse(body, x - 20, y - 10, 40, 22);
                g.FillEllipse(body, x + 12, y - 18, 16, 16);
            }
            using (Brush wing = new SolidBrush(Color.FromArgb(120, 125, 135)))
            {
                float flap = (float)Math.Sin(tick * 0.4) * 8;
                PointF[] w = { new PointF(x - 4, y - 4), new PointF(x - 18, y - 16 - flap), new PointF(x + 8, y - 8) };
                g.FillPolygon(wing, w);
            }
            using (Brush beak = new SolidBrush(Color.Orange))
            {
                PointF[] bk = { new PointF(x + 27, y - 12), new PointF(x + 35, y - 9), new PointF(x + 27, y - 6) };
                g.FillPolygon(beak, bk);
            }
            using (Brush eye = new SolidBrush(Color.Black))
                g.FillEllipse(eye, x + 20, y - 14, 3, 3);
        }

        // 爷爷：x,y 为脚底位置，armAngle 为右臂角度（0=水平向右）
        void DrawGrandpa(Graphics g, float x, float y, float armAngle)
        {
            using (Pen leg = new Pen(Color.FromArgb(80, 60, 40), 9))
            {
                g.DrawLine(leg, x - 10, y, x - 10, y - 45);
                g.DrawLine(leg, x + 10, y, x + 10, y - 45);
            }
            using (Brush shirt = new SolidBrush(Color.FromArgb(90, 110, 150)))
                g.FillRectangle(shirt, x - 24, y - 115, 48, 72);
            using (Brush skin = new SolidBrush(Color.FromArgb(255, 220, 185)))
                g.FillEllipse(skin, x - 19, y - 155, 38, 38);
            using (Brush beard = new SolidBrush(Color.FromArgb(235, 235, 235)))
                g.FillEllipse(beard, x - 15, y - 136, 30, 20);
            using (Brush eye = new SolidBrush(Color.Black))
            {
                g.FillEllipse(eye, x - 9, y - 145, 4, 4);
                g.FillEllipse(eye, x + 5, y - 145, 4, 4);
            }
            using (Pen brow = new Pen(Color.FromArgb(90, 60, 30), 3))
            {
                g.DrawLine(brow, x - 12, y - 152, x - 4, y - 148);
                g.DrawLine(brow, x + 12, y - 152, x + 4, y - 148);
            }
            GraphicsState st = g.Save();
            g.TranslateTransform(x + 20, y - 105);
            g.RotateTransform(armAngle);
            using (Brush sleeve = new SolidBrush(Color.FromArgb(90, 110, 150)))
                g.FillRectangle(sleeve, 0, -7, 42, 14);
            using (Brush skin = new SolidBrush(Color.FromArgb(255, 220, 185)))
            {
                g.FillRectangle(skin, 42, -6, 22, 12);
                g.FillEllipse(skin, 60, -9, 18, 18);
            }
            g.Restore(st);
        }

        // 弯腰挨打的小孩：x,y 为脚底
        void DrawKidBent(Graphics g, float x, float y)
        {
            using (Pen leg = new Pen(Color.FromArgb(60, 80, 140), 8))
            {
                g.DrawLine(leg, x + 12, y, x + 12, y - 35);
                g.DrawLine(leg, x + 26, y, x + 26, y - 35);
            }
            using (Brush pants = new SolidBrush(Color.FromArgb(70, 90, 160)))
                g.FillEllipse(pants, x - 32, y - 62, 44, 34);
            using (Brush shirt = new SolidBrush(Color.FromArgb(210, 80, 70)))
                g.FillEllipse(shirt, x - 6, y - 58, 52, 28);
            using (Brush skin = new SolidBrush(Color.FromArgb(255, 225, 195)))
                g.FillEllipse(skin, x + 40, y - 46, 26, 26);
            using (Pen arm = new Pen(Color.FromArgb(255, 225, 195), 6))
                g.DrawLine(arm, x + 34, y - 34, x + 30, y - 6);
            using (Brush eye = new SolidBrush(Color.Black))
                g.FillEllipse(eye, x + 56, y - 38, 3, 3);
            using (Pen mouth = new Pen(Color.FromArgb(150, 60, 50), 2))
                g.DrawArc(mouth, x + 52, y - 30, 10, 8, 0, 180);
        }

        // 站立/被举起的小孩：x,y 为脚底
        void DrawKid(Graphics g, float x, float y, bool panic)
        {
            using (Pen leg = new Pen(Color.FromArgb(60, 80, 140), 7))
            {
                g.DrawLine(leg, x - 7, y, x - 7, y - 26);
                g.DrawLine(leg, x + 7, y, x + 7, y - 26);
            }
            using (Brush shirt = new SolidBrush(Color.FromArgb(210, 80, 70)))
                g.FillRectangle(shirt, x - 15, y - 62, 30, 38);
            using (Brush skin = new SolidBrush(Color.FromArgb(255, 225, 195)))
                g.FillEllipse(skin, x - 13, y - 88, 26, 26);
            using (Pen arm = new Pen(Color.FromArgb(255, 225, 195), 6))
            {
                if (panic)
                {
                    float wave = (float)Math.Sin(tick * 0.5) * 8;
                    g.DrawLine(arm, x - 13, y - 56, x - 28, y - 80 - wave);
                    g.DrawLine(arm, x + 13, y - 56, x + 28, y - 80 + wave);
                }
                else
                {
                    g.DrawLine(arm, x - 13, y - 56, x - 22, y - 34);
                    g.DrawLine(arm, x + 13, y - 56, x + 22, y - 34);
                }
            }
            using (Brush eye = new SolidBrush(Color.Black))
            {
                g.FillEllipse(eye, x - 7, y - 80, 3, 3);
                g.FillEllipse(eye, x + 4, y - 80, 3, 3);
            }
            if (panic)
                using (Brush mouth = new SolidBrush(Color.FromArgb(150, 60, 50)))
                    g.FillEllipse(mouth, x - 4, y - 72, 8, 9);
        }

        // 来帮忙的朋友：绿衣服黄帽子，跑步姿势
        void DrawFriend(Graphics g, float x, float y)
        {
            float run = (float)Math.Sin(tick * 0.6) * 10;
            using (Pen leg = new Pen(Color.FromArgb(60, 80, 140), 7))
            {
                g.DrawLine(leg, x - 6, y - 24, x - 14 - run, y);
                g.DrawLine(leg, x + 6, y - 24, x + 14 + run, y);
            }
            using (Brush shirt = new SolidBrush(Color.FromArgb(70, 160, 90)))
                g.FillRectangle(shirt, x - 15, y - 60, 30, 38);
            using (Brush skin = new SolidBrush(Color.FromArgb(255, 225, 195)))
                g.FillEllipse(skin, x - 13, y - 86, 26, 26);
            using (Brush hat = new SolidBrush(Color.FromArgb(240, 190, 60)))
                g.FillEllipse(hat, x - 15, y - 92, 30, 12);
            using (Pen arm = new Pen(Color.FromArgb(255, 225, 195), 6))
            {
                g.DrawLine(arm, x + 13, y - 54, x + 30, y - 62 - run);
                g.DrawLine(arm, x - 13, y - 54, x - 28, y - 46 + run);
            }
            using (Brush eye = new SolidBrush(Color.Black))
            {
                g.FillEllipse(eye, x - 6, y - 78, 3, 3);
                g.FillEllipse(eye, x + 5, y - 78, 3, 3);
            }
            using (Pen smile = new Pen(Color.FromArgb(150, 60, 50), 2))
                g.DrawArc(smile, x - 5, y - 72, 10, 6, 0, 180);
        }

        void DrawFire(Graphics g)
        {
            int top = FireTop;
            bool ngt = night;

            /* 草地地面 */
            using (Brush grass = new SolidBrush(ngt ? Color.FromArgb(44, 69, 36) : Color.FromArgb(95, 158, 62)))
                g.FillRectangle(grass, 0, top, LW, LH - top);
            using (Pen blade = new Pen(ngt ? Color.FromArgb(36, 58, 28) : Color.FromArgb(77, 138, 51), 2))
            {
                blade.StartCap = System.Drawing.Drawing2D.LineCap.Round;
                blade.EndCap = System.Drawing.Drawing2D.LineCap.Round;
                for (int i = 0; i < 46; i++)
                {
                    float gx = (i * 67 + 13) % LW, gy = top + 16 + (i * 41) % (LH - top - 26);
                    g.DrawLine(blade, gx, gy, gx - 3, gy - 9);
                    g.DrawLine(blade, gx, gy, gx + 3, gy - 8);
                }
            }

            /* 柴火堆：树枝堆叠 */
            for (int r = 0; r < 5; r++)
            {
                float wy = top + 26 + r * 14;
                for (int b = 0; b < 7; b++)
                {
                    float bx = 20 + b * ((LW - 40) / 6f) + (r % 2 == 1 ? 24 : -24);
                    float blen = 90 + (b * 29) % 50;
                    var st = g.Save();
                    g.TranslateTransform(bx, wy);
                    g.RotateTransform((b + r) % 2 == 1 ? 7f : -7f);
                    using (Brush wood = new SolidBrush((b + r) % 2 == 1
                        ? (ngt ? Color.FromArgb(62, 42, 22) : Color.FromArgb(107, 69, 38))
                        : (ngt ? Color.FromArgb(74, 48, 26) : Color.FromArgb(124, 82, 48))))
                        g.FillRectangle(wood, -blen / 2, -4, blen, 9);
                    g.Restore(st);
                }
            }
            using (Pen cross = new Pen(ngt ? Color.FromArgb(51, 34, 15) : Color.FromArgb(95, 61, 31), 7))
            {
                cross.StartCap = System.Drawing.Drawing2D.LineCap.Round;
                cross.EndCap = System.Drawing.Drawing2D.LineCap.Round;
                g.DrawLine(cross, 10, top + 96, LW - 10, top + 14);
                g.DrawLine(cross, LW - 10, top + 96, 10, top + 14);
            }

            /* 火光光晕（多层半透明椭圆） */
            for (int a = 0; a < 3; a++)
            {
                int rad = 90 + a * 30;
                using (Brush glow = new SolidBrush(Color.FromArgb(ngt ? 38 : 24, 255, 160, 60)))
                    g.FillEllipse(glow, LW / 2 - rad, top - 14 - rad, rad * 2, rad * 2);
            }

            /* 火焰（多簇，真实摇曳） */
            int fn = 6;
            for (int f = 0; f < fn; f++)
            {
                float fx = 26 + f * ((LW - 52) / (fn - 1f));
                float h = 68 + 26 * (float)Math.Sin(tick * 0.18 + f * 1.7);
                float sway = (float)Math.Sin(tick * 0.13 + f * 2.1) * 9;

                using (Brush outer = new SolidBrush(Color.FromArgb(226, 87, 28)))
                {
                    PointF[] t = {
                        new PointF(fx - 24, top + 4),
                        new PointF(fx - 12 + sway, top - h * 0.6f),
                        new PointF(fx + sway, top - h),
                        new PointF(fx + 12 + sway, top - h * 0.6f),
                        new PointF(fx + 24, top + 4)
                    };
                    g.FillPolygon(outer, t);
                }
                using (Brush mid = new SolidBrush(Color.FromArgb(255, 155, 46)))
                {
                    PointF[] t = {
                        new PointF(fx - 13, top + 4),
                        new PointF(fx - 6 + sway, top - h * 0.42f),
                        new PointF(fx + sway, top - h * 0.7f),
                        new PointF(fx + 6 + sway, top - h * 0.42f),
                        new PointF(fx + 13, top + 4)
                    };
                    g.FillPolygon(mid, t);
                }
                using (Brush core = new SolidBrush(Color.FromArgb(255, 216, 115)))
                {
                    PointF[] t = {
                        new PointF(fx - 6, top + 4),
                        new PointF(fx + sway, top - h * 0.3f),
                        new PointF(fx + 6, top + 4)
                    };
                    g.FillPolygon(core, t);
                }
            }

            /* 火星粒子 */
            using (Brush ember = new SolidBrush(Color.FromArgb(255, 205, 90)))
            {
                for (int s = 0; s < 10; s++)
                {
                    float sy = top - 16 - ((tick * (1.4f + s * 0.35f) + s * 37) % 130);
                    float sx = LW / 2 + (float)Math.Sin(tick * 0.3 + s * 2.4) * (22 + s * 9);
                    g.FillEllipse(ember, sx - 2, sy - 2, 4, 4);
                }
            }
        }

        void DrawNightSky(Graphics g)
        {
            for (int i = 0; i < 30; i++)
            {
                float sx = (i * 73) % LW, sy = (i * 47) % (FireTop - 60) + 20;
                float tw = 0.5f + 0.5f * (float)Math.Sin(tick * 0.06 + i * 1.9);
                int a = (int)(60 + 170 * tw);
                using (Brush star = new SolidBrush(Color.FromArgb(a, 255, 255, 255)))
                    g.FillEllipse(star, sx - 1.5f, sy - 1.5f, 3, 3);
            }
            using (Brush moon = new SolidBrush(Color.FromArgb(245, 240, 216)))
                g.FillEllipse(moon, LW - 96, 44, 52, 52);
            using (Brush shadow = new SolidBrush(Color.FromArgb(10, 24, 48)))
                g.FillEllipse(shadow, LW - 86, 38, 44, 44);
        }

        void DrawParticles(Graphics g)
        {
            foreach (Particle p in parts)
            {
                int a = Math.Min(255, p.Life * 8);
                if (p.Kind == 0)
                    using (Brush b = new SolidBrush(Color.FromArgb(a, 255, 252, 240)))
                    {
                        g.FillEllipse(b, p.X - 5, p.Y - 5, 10, 10);
                        g.FillEllipse(b, p.X - 9, p.Y - 1, 8, 8);
                        g.FillEllipse(b, p.X + 1, p.Y - 1, 8, 8);
                    }
                else if (p.Kind == 1)
                    using (Brush b = new SolidBrush(Color.FromArgb(a, 110, 110, 110)))
                        g.FillEllipse(b, p.X - 4, p.Y - 4, 8, 8);
                else if (p.Kind == 3)
                    using (Brush b = new SolidBrush(Color.FromArgb(a, 80, 140, 255)))
                        g.FillEllipse(b, p.X - 3, p.Y - 4, 6, 9);
                else
                    using (Brush b = new SolidBrush(Color.FromArgb(a, 255, 160, 40)))
                        g.FillEllipse(b, p.X - 3, p.Y - 3, 6, 6);
            }
        }

        void DrawCentered(Graphics g, string s, Font f, Brush b, float y)
        {
            // 按自定义字体是否覆盖拆段，未覆盖字符（·①②等）回退系统字体，避免方框
            List<string> runs = new List<string>();
            List<bool> useCustom = new List<bool>();
            System.Text.StringBuilder cur = new System.Text.StringBuilder();
            bool curCustom = true;
            for (int i = 0; i < s.Length; i++)
            {
                bool cov = FallbackChars.IndexOf(s[i]) < 0;
                if (cur.Length == 0) curCustom = cov;
                if (cov != curCustom)
                {
                    runs.Add(cur.ToString()); useCustom.Add(curCustom);
                    cur.Length = 0; curCustom = cov;
                }
                cur.Append(s[i]);
            }
            if (cur.Length > 0) { runs.Add(cur.ToString()); useCustom.Add(curCustom); }

            Font fb = null;
            float total = 0;
            float[] widths = new float[runs.Count];
            for (int i = 0; i < runs.Count; i++)
            {
                Font use = useCustom[i] ? f : (fb != null ? fb : (fb = new Font("Microsoft YaHei", f.Size, f.Style)));
                widths[i] = g.MeasureString(runs[i], use).Width;
                total += widths[i];
            }
            float x = (LW - total) / 2;
            for (int i = 0; i < runs.Count; i++)
            {
                Font use = useCustom[i] ? f : fb;
                g.DrawString(runs[i], use, b, x, y);
                x += widths[i];
            }
            if (fb != null) fb.Dispose();
        }

        void DrawEndingAnim(Graphics g)
        {
            using (Brush red = new SolidBrush(Color.FromArgb(190, 40, 30)))
            using (Brush brown = new SolidBrush(Color.FromArgb(90, 60, 30)))
            using (Brush bubble = new SolidBrush(Color.FromArgb(220, 255, 255, 255)))
            {
                if (endingType == 1)
                {
                    // 坏结局①：被爷爷打屁股
                    float angle = -30 + 60 * (0.5f + 0.5f * (float)Math.Sin(animTick * 0.25));
                    DrawGrandpa(g, 350, 470, angle);
                    DrawKidBent(g, 480, 470);
                    Pigeon pg1 = new Pigeon(); pg1.X = 80 + animTick * 2.2f; pg1.Y = 110; pg1.VX = 2;
                    Pigeon pg2 = new Pigeon(); pg2.X = 760 - animTick * 1.6f; pg2.Y = 85; pg2.VX = -2;
                    DrawPigeon(g, pg1);
                    DrawPigeon(g, pg2);
                    if (angle > 22)
                        g.DrawString("啪！", fTitle, red, 430, 350);
                    g.FillRectangle(bubble, 180, 160, 540, 56);
                    DrawCentered(g, "爷爷：忙活半天，一个爆米花都没吃着！", fBig, brown, 176);
                    DrawCentered(g, "坏结局 ①：被爷爷打屁股", fBig, red, FireTop - 46);
                }
                else
                {
                    // 坏结局②：被爷爷丢进火堆
                    float armAngle = animTick < 30 ? -80 + animTick : -50;
                    DrawGrandpa(g, 200, FireTop + 20, armAngle);
                    if (animTick < 30)
                    {
                        DrawKid(g, 260, 380 - animTick * 2, false);
                    }
                    else if (animTick < 90)
                    {
                        float u = (animTick - 30) / 60f;
                        float kx = 260 + 340 * u;
                        float ky = 320 + (FireTop + 40 - 320) * u - 150 * (float)Math.Sin(Math.PI * u);
                        DrawKid(g, kx, ky, true);
                    }
                    else
                    {
                        for (int i = 0; i < 3; i++)
                        {
                            float fx = 560 + i * 40;
                            float h = 75 + 20 * (float)Math.Sin(tick * 0.3 + i * 2);
                            using (Brush outer = new SolidBrush(Color.FromArgb(235, 100, 15)))
                            {
                                PointF[] t = { new PointF(fx - 24, FireTop + 55), new PointF(fx, FireTop + 55 - h), new PointF(fx + 24, FireTop + 55) };
                                g.FillPolygon(outer, t);
                            }
                        }
                        float bob = (float)Math.Sin(tick * 0.4) * 5;
                        using (Brush skin = new SolidBrush(Color.FromArgb(255, 225, 195)))
                            g.FillEllipse(skin, 587, FireTop - 22 + bob, 26, 26);
                        using (Brush eye = new SolidBrush(Color.Black))
                        {
                            g.FillEllipse(eye, 593, FireTop - 14 + bob, 3, 3);
                            g.FillEllipse(eye, 604, FireTop - 14 + bob, 3, 3);
                        }
                        using (Pen arm = new Pen(Color.FromArgb(255, 225, 195), 6))
                        {
                            float wave = (float)Math.Sin(tick * 0.5) * 8;
                            g.DrawLine(arm, 588, FireTop + 2 + bob, 572, FireTop - 26 - wave);
                            g.DrawLine(arm, 612, FireTop + 2 + bob, 628, FireTop - 26 + wave);
                        }
                        g.DrawString("烫烫烫！救命呀～", fBig, red, 640, FireTop - 70 + bob);
                    }
                    g.FillRectangle(bubble, 160, 120, 580, 56);
                    DrawCentered(g, "爷爷：玉米全烧成炭了！你也进去烤烤吧！", fBig, brown, 136);
                    DrawCentered(g, "坏结局 ②：被爷爷丢进火堆", fBig, red, 200);
                }
                DrawCentered(g, "（卡通演出，点击可跳过）", fSmall, brown, LH - 30);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            using (Brush bar = new SolidBrush(Color.FromArgb(45, 30, 20)))
                g.FillRectangle(bar, 0, 0, ClientSize.Width, ClientSize.Height);

            float s = Math.Min(ClientSize.Width / (float)LW, ClientSize.Height / (float)LH);
            float ox = (ClientSize.Width - LW * s) / 2f;
            float oy = (ClientSize.Height - LH * s) / 2f;
            g.TranslateTransform(ox, oy);
            g.ScaleTransform(s, s);
            g.SetClip(new RectangleF(0, 0, LW, LH));
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;

            Color skyTop = night ? Color.FromArgb(10, 24, 48) : Color.FromArgb(175, 215, 245);
            Color skyBot = night ? Color.FromArgb(29, 47, 74) : Color.FromArgb(255, 240, 205);
            using (Brush sky = new LinearGradientBrush(new Rectangle(0, 0, LW, LH), skyTop, skyBot, 90f))
                g.FillRectangle(sky, 0, 0, LW, LH);

            if (night) DrawNightSky(g);
            DrawFire(g);

            if (phase == 0)
            {
                using (Brush dark = new SolidBrush(Color.FromArgb(120, 70, 10)))
                using (Brush brown = new SolidBrush(Color.FromArgb(90, 60, 30)))
                {
                    DrawCentered(g, "烧玉米小游戏", fTitle, dark, 55);
                    DrawCentered(g, "—— 爷爷在山东省的玉米地 ——", fMid, brown, 120);
                    DrawCentered(g, "快丰收了，鸽子却来偷吃玉米粒！", fMid, brown, 158);
                    DrawCentered(g, "左键剥粒做爆米花 · 右键整根烧着玩 · 点鸽子赶跑它", fSmall, brown, 490);
                    DrawCentered(g, "空格快速开局 · Esc 返回/退出 · 无尽模式藏着一个好结局！", fSmall, brown, 515);
                }
                foreach (Btn b in GetButtons()) DrawButton(g, b);
                return;
            }

            if (phase == 3)
            {
                using (Brush dark = new SolidBrush(Color.FromArgb(120, 70, 10)))
                using (Brush brown = new SolidBrush(Color.FromArgb(90, 60, 30)))
                {
                    DrawCentered(g, "设置", fTitle, dark, 45);
                    g.DrawString("难度", fBig, brown, 200, 148);
                    g.DrawString("时长", fBig, brown, 200, 213);
                    g.DrawString("音效", fBig, brown, 200, 278);
                    g.DrawString("画面", fBig, brown, 200, 343);
                    g.DrawString("夜间模式", fBig, brown, 200, 408);
                }
                foreach (Btn b in GetButtons()) DrawButton(g, b);
                return;
            }

            if (phase == 4)
            {
                DrawParticles(g);
                DrawEndingAnim(g);
                return;
            }

            if (phase == 5)
            {
                foreach (Corn c in corns) DrawCorn(g, c);
                foreach (Pigeon p in pigeons) DrawPigeon(g, p);
                DrawParticles(g);
                float fx = -40 + (LW + 80) * animTick / 100f;
                DrawFriend(g, fx, FireTop - 12);
                using (Brush green = new SolidBrush(Color.FromArgb(30, 130, 60)))
                using (Brush brown = new SolidBrush(Color.FromArgb(90, 60, 30)))
                {
                    DrawCentered(g, "朋友来帮忙啦！玉米唰唰全收走！", fBig, green, 80);
                    DrawCentered(g, "好结局：朋友的力量 · " + Math.Max(0, 3 - animTick / 34) + " 秒后丰收", fMid, brown, 120);
                }
                return;
            }

            foreach (Corn c in corns) DrawCorn(g, c);
            foreach (Pigeon p in pigeons) DrawPigeon(g, p);
            DrawParticles(g);

            using (Brush band = new SolidBrush(Color.FromArgb(190, 255, 255, 255)))
                g.FillRectangle(band, 0, 0, LW, 42);
            using (Brush txt = new SolidBrush(Color.FromArgb(100, 60, 10)))
            {
                g.DrawString("爆米花 " + popcorn + " 个", fBig, txt, 20, 6);
                g.DrawString("焦炭 " + charred, fMid, txt, 240, 11);
                g.DrawString("护粮 " + saved, fMid, txt, 340, 11);
                g.DrawString("被叼走 " + stolen, fMid, txt, 440, 11);
                g.DrawString("Esc 菜单", fSmall, txt, 570, 13);
                string t = Endless ? "无尽模式" : "剩余 " + (int)Math.Ceiling(timeLeft) + " 秒";
                SizeF sz = g.MeasureString(t, fBig);
                g.DrawString(t, fBig, txt, LW - sz.Width - 20, 6);
            }

            if (msgTicks > 0 && msg.Length > 0)
                using (Brush b = new SolidBrush(Color.FromArgb(160, 60, 20)))
                    DrawCentered(g, msg, fBig, b, FireTop - 46);

            if (phase == 1 && Endless && popcorn == 666 && tick % 24 < 15)
                using (Brush hb = new SolidBrush(Color.FromArgb(30, 130, 60)))
                    DrawCentered(g, "正好 666 个爆米花！按 F 键召唤朋友！", fBig, hb, 60);

            if (phase == 2)
            {
                using (Brush mask = new SolidBrush(Color.FromArgb(210, 255, 250, 235)))
                    g.FillRectangle(mask, 130, 100, 640, 360);
                using (Brush dark = new SolidBrush(Color.FromArgb(120, 70, 10)))
                using (Brush brown = new SolidBrush(Color.FromArgb(90, 60, 30)))
                using (Brush red = new SolidBrush(Color.FromArgb(190, 40, 30)))
                using (Brush green = new SolidBrush(Color.FromArgb(30, 130, 60)))
                {
                    if (endingType == 3)
                    {
                        DrawCentered(g, "好结局：朋友的力量", fTitle, green, 125);
                        DrawCentered(g, "玉米全被捡光了，只要有朋友，无限都能变有限！！！", fMid, brown, 195);
                    }
                    else if (endingType == 1)
                    {
                        DrawCentered(g, "坏结局①：被爷爷打屁股！", fTitle, red, 125);
                        DrawCentered(g, "爆米花 0 个，爷爷气坏了！", fMid, brown, 195);
                    }
                    else if (endingType == 2)
                    {
                        DrawCentered(g, "坏结局②：被爷爷丢进火堆！", fTitle, red, 125);
                        DrawCentered(g, "玉米全烧焦了，一根都没收到！", fMid, brown, 195);
                    }
                    else
                    {
                        DrawCentered(g, "秋收结束！", fTitle, dark, 125);
                        int good = (int)(TotalTime * 0.6f);
                        int ok = (int)(TotalTime * 0.3f);
                        string rank = popcorn >= good ? "爷爷夸你：丰收大师！" :
                                      popcorn >= ok ? "爆米花好手！" : "爷爷说：光玩火啦，哈哈哈！";
                        DrawCentered(g, rank, fBig, dark, 195);
                    }
                    DrawCentered(g, "爆米花 " + popcorn + " 个 · 焦炭 " + charred + " 根", fBig, brown, 250);
                    DrawCentered(g, "赶跑鸽子 " + saved + " 次 · 被叼走 " + stolen + " 根", fMid, brown, 295);
                    if (endingType == 1 || endingType == 2)
                        DrawCentered(g, "下次记得：左键点玉米做爆米花，别全烧焦！", fSmall, brown, 335);
                }
                foreach (Btn b in GetButtons()) DrawButton(g, b);
            }
        }

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new GameForm());
        }
    }
}
