using System.Windows.Forms;

namespace KanjiDifferenceHunt
{
    public partial class FormGame : Form
    {
        string correctText = "荻";           // 正解の文字：1つだけ
        string mistakeText = "萩";           // 間違いの文字：24個並ぶ
        double nowTime;                      // 経過時間

        public FormGame()
        {
            InitializeComponent();
        }

        // 画面下部の25個のボタンのいずれかをクリックしたとき（共通で呼ばれる）
        private void Button1_Click(object sender, EventArgs e)
        {
            if (((Button)sender).Text == correctText)
            {
                Timer1.Stop();                //時間の計測終了
            }
            else
            {
                nowTime = nowTime + 10;       // ペナルティー
            }
        }


        // スタートボタンをクリックしたとき
        private void ButtonStart_Click(object sender, EventArgs e)
        {
            textHunt.Text = correctText;      // 探す文字を表示
            Random rnd = new Random();        // 乱数を生成するためのインスタンスを生成
            int randomResult = rnd.Next(25);  // 0～24の乱数を取得

            // splitContainerの下部のPanel2に乗っている
            // ButtonのTextをすべて間違いの文字にする
            for (int i = 0; i < SplitContainer1.Panel2.Controls.Count; i++)
            {
                SplitContainer1.Panel2.Controls[i].Text = mistakeText;
            }

            // ランダムで1つだけ正解の文字にする。
            SplitContainer1.Panel2.Controls[randomResult].Text = correctText;

            // タイマースタート
            nowTime = 0; // タイマーの初期化
            Timer1.Start();
        }


        // 0.02秒置きに呼ばれるタイマーのイベントハンドラ
        private void Timer1_Tick(object sender, EventArgs e)
        {
            nowTime = nowTime + 0.02;
            textTimer.Text = nowTime.ToString("0.00");
        }
    }

}
    




