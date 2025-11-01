using System.Diagnostics;
using System.Numerics;

namespace zuoye2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region 控制台初始化
            int w = 50, h = 30;
            ConsoleInit(w, h);
            E_SceneType nowscene = E_SceneType.begin;
            #endregion
            #region 场景切换
            while (true)
            {
                switch (nowscene)
                {
                    case E_SceneType.begin:
                        #region 开始界面逻辑
                        Console.Clear();
                        GameBegin(w, h, ref nowscene);
                        #endregion
                        break;
                    case E_SceneType.game:
                        #region 游戏界面逻辑
                        Console.Clear();
                        //游戏场景逻辑
                        Gameing(w, h,ref nowscene);
                        #endregion
                        break;
                    case E_SceneType.end:
                        #region 结束场景逻辑
                        Console.Clear();
                        end(w, h,ref nowscene);
                        #endregion
                        break;
                    default:
                        break;
                }
            }

            #endregion
        }
        #region 控制台初始化函数
        static void ConsoleInit(int w, int h)
        {
            Console.CursorVisible = false;
            Console.SetWindowSize(w, h);
            Console.SetBufferSize(w, h);
        }
        #endregion

        #region 开始场景逻辑
        static void GameBegin(int w, int h, ref E_SceneType nowscene)
        {
            //开始场景循环
            Console.SetCursorPosition(w / 2 - 3, 8);
            Console.Write("飞行棋");
            //当前选的开始或退出
            int nowchoice = 0;
            bool isquit = true;
            while (isquit)
            {
                Console.SetCursorPosition(w / 2 - 4, 13);
                Console.ForegroundColor = nowchoice == 0 ? ConsoleColor.Red : ConsoleColor.White;
                Console.Write("开始游戏");
                Console.SetCursorPosition(w / 2 - 4, 15);
                Console.ForegroundColor = nowchoice == 1 ? ConsoleColor.Red : ConsoleColor.White;
                Console.Write("退出游戏");
                switch (Console.ReadKey(true).Key)
                {
                    //向上移动逻辑
                    case ConsoleKey.W:
                        nowchoice--;
                        if (nowchoice < 0)
                        {
                            nowchoice = 0;
                        }
                        break;
                    //向下移动逻辑
                    case ConsoleKey.S:
                        nowchoice++;
                        if (nowchoice > 1)
                        {
                            nowchoice = 1;
                        }
                        break;
                    //确认逻辑
                    case ConsoleKey.J:
                        if (nowchoice == 0)
                        {
                            nowscene = E_SceneType.game;
                            isquit = false;
                        }
                        else
                        {
                            Environment.Exit(0);
                        }
                        break;
                }
            }
        }

        #endregion

        #region 游戏场景逻辑
        static void Gameing(int w, int h, ref E_SceneType type)
        {
            //绘画不变的信息红墙
            Drawwall(w, h);
            //绘画地图
            Map map = new Map(14,3,80);
            map.Draw();
            //绘制玩家
            Player player = new Player(0,E_player.player);
            Player computer = new Player(0,E_player.computer);
            Drawchonghe(player, computer,map);
            bool gameover = false;
            while (true)
            {
                //用户
                Console.ReadKey(true);
                gameover = dubo(w, h, map, ref player,ref computer);
                map.Draw();
                Drawchonghe(player, computer, map);
                if(gameover)
                {
                    Console.ReadKey(true);
                    type = E_SceneType.end;
                    break;
                }
                //电脑
                Console.ReadKey(true);
                gameover = dubo(w, h, map, ref computer, ref player);
                map.Draw();
                Drawchonghe(player, computer, map);
                if (gameover)
                {
                    Console.ReadKey(true);
                    type = E_SceneType.end;
                    break;
                }
            }
        }

        //清空控制台
        static void remove(int h)
        {
            Console.SetCursorPosition(2, h - 5);
            Console.Write("                                         ");
            Console.SetCursorPosition(2, h - 4);
            Console.Write("                                         ");
            Console.SetCursorPosition(2, h - 3);
            Console.Write("                                         ");
            Console.SetCursorPosition(2, h - 2);
            Console.Write("                                         ");
        }
        //扔骰子的逻辑
        static bool dubo(int w,int h,Map map,ref Player p,ref Player p2)
        {
            remove(h);
            Console.ForegroundColor = p.type == E_player.player ? ConsoleColor.Cyan : ConsoleColor.Magenta;
            if (p.isPause == true)
            {
                Console.SetCursorPosition(2, h - 5);
                Console.Write("处于暂停点，{0}需要暂停一回合", p.type == E_player.player ? "你" : "电脑");
                p.isPause = false;
                return false;
            }
            Random r = new Random();
            int num = r.Next(1,7);
            p.nowindex += num;

            Console.SetCursorPosition(2, h - 5);
            Console.Write("{0}扔出的点数为:{1}", p.type == E_player.player ? "你" : "电脑",num);
            if (p.nowindex >= map.grids.Length - 1)
            {
                p.nowindex = map.grids.Length - 1;
                if(p.type == E_player.player)
                {
                    Console.Write("恭喜你，你率先到达了终点！");
                }
                else
                {
                    Console.Write("很遗憾，电脑率先到达终点~~~");
                }
                Console.SetCursorPosition(2, h - 3);
                Console.Write("请按任意键结束游戏");
                    return true;
            }
            else
            {
                Grid grid = map.grids[p.nowindex];
                switch (grid.type)
                {
                    case E_gezi.normal:
                        Console.SetCursorPosition(2, h - 4);
                        Console.Write("{0}到达了一个安全位置",p.type == E_player.player ? "你" : "电脑");
                        Console.SetCursorPosition(2, h - 3);
                        Console.Write("请按任意键让{0}扔骰子", p.type == E_player.player ? "电脑" : "你");
                        break;
                    case E_gezi.boom:
                        p.nowindex -= 5;
                        if(p.nowindex < 0)
                        {
                            p.nowindex = 0;
                        }
                        Console.SetCursorPosition(2, h - 4);
                        Console.Write("{0}踩到了炸弹，退回5格", p.type == E_player.player ? "你" : "电脑");
                        Console.SetCursorPosition(2, h - 3);
                        Console.Write("请按任意键让{0}扔骰子", p.type == E_player.player ? "电脑" : "你");
                        break;
                    case E_gezi.pause:
                        p.isPause = true;
                        Console.SetCursorPosition(2, h - 4);
                        Console.Write("到达了暂停点，你需要暂停一回合", p.type == E_player.player ? "你" : "电脑");
                        Console.SetCursorPosition(2, h - 3);
                        Console.Write("请按任意键让{0}扔骰子", p.type == E_player.player ? "电脑" : "你");
                        break;
                    case E_gezi.tunnel:
                        num = r.Next(1,91);
                        Console.SetCursorPosition(2, h - 4);
                        Console.Write("{0}踩到了时空隧道", p.type == E_player.player ? "你" : "电脑");
                        if (num < 30)
                        {
                            p.nowindex -= 5;
                            if (p.nowindex < 0)
                            {
                                p.nowindex = 0;
                            }
                            Console.SetCursorPosition(2, h - 3);
                            Console.Write("触发倒退5格");
                        }
                        else if(num <= 60)
                        {
                            p.isPause = true;
                            Console.SetCursorPosition(2, h - 3);
                            Console.Write("触发暂停一回合");
                        }
                        else
                        {
                            int tt = p.nowindex;
                            p.nowindex = p2.nowindex;
                            p2.nowindex = tt;
                            Console.SetCursorPosition(2, h - 3);
                            Console.Write("惊喜,触发交换位置");
                        }
                        
                        Console.SetCursorPosition(2, h - 2);
                        Console.Write("请按任意键让{0}扔骰子", p.type == E_player.player ? "电脑" : "你");
                        break;
                }
            }

            return false;
        }
        //处理玩家与电脑重合的函数
        static void Drawchonghe(Player player,Player computer,Map map)
        {
            if(player.nowindex == computer.nowindex)
            {
                Grid grid = map.grids[player.nowindex];
                Console.SetCursorPosition(grid.pos.x, grid.pos.y);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.Write("◎");
            }
            else
            {
                player.Draw(map);
                computer.Draw(map);
            }
        }
        //画墙的逻辑处理
        static void Drawwall(int w, int h)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            //横着的墙
            for (int i = 0; i < w; i += 2)
            {
                //上方的墙
                Console.SetCursorPosition(i, 0);
                Console.Write("■");
                //下方的墙
                Console.SetCursorPosition(i, h - 1);
                Console.Write("■");
                //中间的两个墙
                Console.SetCursorPosition(i, h - 6);
                Console.Write("■");
                Console.SetCursorPosition(i, h - 11);
                Console.Write("■");

            }
            for (int i = 0; i < h; i++)
            {
                //上方的墙
                Console.SetCursorPosition(0, i);
                Console.Write("■");
                //下方的墙
                Console.SetCursorPosition(w - 2, i);
                Console.Write("■");
            }
            //文字信息
            Console.ForegroundColor = ConsoleColor.White;
            Console.SetCursorPosition(2, h - 10);
            Console.Write("□ 普通格子");
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.SetCursorPosition(2, h - 9);
            Console.Write("‖：暂停，一回合不动");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.SetCursorPosition(25, h - 9);
            Console.Write("●：炸弹，倒退5格");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.SetCursorPosition(2, h - 8);
            Console.Write("¤：时空隧道，随机倒退，暂停，换位置");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.SetCursorPosition(2, h - 7);
            Console.Write("★：玩家");
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.SetCursorPosition(14, h - 7);
            Console.Write("▲：电脑");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.SetCursorPosition(25, h - 7);
            Console.Write("◎：玩家电脑重合");
            Console.ForegroundColor = ConsoleColor.White;
            Console.SetCursorPosition(2, h - 5);
            Console.Write("按任意键扔骰子");
        }
        #endregion

        #region 结束场景逻辑
        static void end(int w,int h,ref E_SceneType nowscene)
        {
            Console.SetCursorPosition(w / 2 - 4, 8);
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.Write("游戏结束");
            //当前选的开始或退出
            int nowchoice = 0;
            bool isquit = true;
            while (isquit)
            {
                Console.SetCursorPosition(w / 2 - 5, 13);
                Console.ForegroundColor = nowchoice == 0 ? ConsoleColor.Red : ConsoleColor.White;
                Console.Write("回到主菜单");
                Console.SetCursorPosition(w / 2 - 4, 15);
                Console.ForegroundColor = nowchoice == 1 ? ConsoleColor.Red : ConsoleColor.White;
                Console.Write("退出游戏");
                switch (Console.ReadKey(true).Key)
                {
                    //向上移动逻辑
                    case ConsoleKey.W:
                        nowchoice--;
                        if (nowchoice < 0)
                        {
                            nowchoice = 0;
                        }
                        break;
                    //向下移动逻辑
                    case ConsoleKey.S:
                        nowchoice++;
                        if (nowchoice > 1)
                        {
                            nowchoice = 1;
                        }
                        break;
                    //确认逻辑
                    case ConsoleKey.J:
                        if (nowchoice == 0)
                        {
                            nowscene = E_SceneType.begin ;
                            isquit = false;
                        }
                        else
                        {
                            Environment.Exit(0);
                        }
                        break;
                }
            }
        }
        #endregion

    }

    //结构体和方法
    #region 枚举场景切换
    enum E_SceneType
    {
        begin,
        game,
        end,
    }
    #endregion

    #region 格子类型枚举
    enum E_gezi
    {
        normal,
        boom,
        pause,
        tunnel,
    }
    //位置信息结构体
    struct Vector2
    {
        public int x, y;
        public Vector2(int x, int y)
        {
            this.x = x;
            this.y = y;
        }
    }
    //格子结构体
    struct Grid
    {
        public E_gezi type;
        public Vector2 pos;

        public Grid(int x, int y, E_gezi type)
        {
            pos.x = x;
            pos.y = y;
            this.type = type;
        }
        //格子画画
        public void Draw()
        {
            Console.SetCursorPosition(pos.x, pos.y);
            switch (type)
            {
                case E_gezi.normal:
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write("□");
                    break;
                case E_gezi.boom:
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.Write("●");
                    break;
                case E_gezi.pause:
                    Console.ForegroundColor = ConsoleColor.Blue;
                    Console.Write("‖");
                    break;
                case E_gezi.tunnel:
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.Write("¤");
                    break;

            }
        }
    }
    #endregion

    #region 地图结构体
    struct Map
    {
        public Grid[] grids;
        public Map(int x, int y, int num)
        {
            int indexX = 0;
            int indexY = 0;
            int step = 2;
            grids = new Grid[num];
            Random r = new Random();
            int randomnum;
            //概率格子
            for (int i = 0; i < num; i++)
            {
                randomnum = r.Next(0, 101);
                if (randomnum < 85 || i == 0 || i == num - 1)
                {
                    grids[i].type = E_gezi.normal;
                }
                else if (randomnum >= 85 && randomnum < 90)
                {
                    grids[i].type = E_gezi.boom;
                }
                else if (randomnum >= 90 && randomnum < 95)
                {
                    grids[i].type = E_gezi.pause;
                }
                else
                {
                    grids[i].type = E_gezi.tunnel;
                }
                grids[i].pos = new Vector2(x, y);
                //画地图的逻辑
                if (indexX == 10)
                {
                    y += 1;
                    indexY++;
                    if (indexY == 2)
                    {
                        indexX = 0;
                        indexY = 0;
                        step = -step;
                    }
                }
                else
                {
                    x += step;
                    indexX++;
                }
            }
        }

        public void Draw()
        {
            for (int i = 0; i < grids.Length; i++)
            {
                grids[i].Draw();
            }
        }
    }
        #endregion

    #region 玩家结构体与枚举
        enum E_player
        {
            player,
            computer,
        }

        struct Player
        {
        public E_player type;
        public int nowindex;
        public bool isPause = false;

            public Player(int index, E_player type)
            {
                nowindex = index;
                this.type = type;
            }
            public void Draw(Map info)
            {
                Grid grid = info.grids[nowindex];
                Console.SetCursorPosition(grid.pos.x, grid.pos.y);
                switch (type)
                {
                    case E_player.player:
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.Write("★");
                        break;
                    case E_player.computer:
                        Console.ForegroundColor = ConsoleColor.Magenta;
                        Console.Write("▲");
                        break;
                }
            }
        }
        #endregion


}