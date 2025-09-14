using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace SlidingPuzzle
{
    public partial class SlidingPuzzle : Form
    {
        int N = 4;
        int[,] tiles;
        Random rand = new Random();
        public SlidingPuzzle()
        {
            InitializeComponent();
            this.Width = 400; this.Height = 420;
            DoubleBuffered = true;
            newGame();
            this.Paint += (s,e)=>draw(e.Graphics);
            this.MouseClick += click;
            Text = "Sliding Puzzle";
        }
        void newGame()
        {
            tiles = new int[N,N];
            var vals = new List<int>();
            for(int i=0;i<N*N;i++)vals.Add(i);
            for(int i=0;i<N;i++)
                for(int j=0;j<N;j++)
                {
                    int idx=rand.Next(vals.Count);
                    tiles[i,j]=vals[idx]; vals.RemoveAt(idx);
                }
        }
        void draw(Graphics g)
        {
            for(int i=0;i<N;i++)
                for(int j=0;j<N;j++)
                {
                    if(tiles[i,j]==0) continue;
                    g.FillRectangle(Brushes.LightBlue, j*90+10, i*90+10, 80, 80);
                    g.DrawString(tiles[i,j].ToString(), Font, Brushes.Black, j*90+40, i*90+40);
                }
        }
        void click(object s, MouseEventArgs e)
        {
            int r = (e.Y-10)/90, c = (e.X-10)/90;
            if(r<0||r>=N||c<0||c>=N) return;
            int[] dr={0,-1,0,1}, dc={-1,0,1,0};
            for(int d=0;d<4;d++)
            {
                int rr=r+dr[d],cc=c+dc[d];
                if(rr>=0&&rr<N&&cc>=0&&cc<N&&tiles[rr,cc]==0)
                {
                    tiles[rr,cc]=tiles[r,c]; tiles[r,c]=0;
                    Invalidate();
                    break;
                }
            }
        }
        [STAThread]
        public static void Main()
        {
            Application.EnableVisualStyles();
            Application.Run(new SlidingPuzzle());
        }
    }
}