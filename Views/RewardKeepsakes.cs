namespace XinTiao
{
    internal sealed partial class RewardIcon
    {
        private void DrawKeepsake(string name)
        {
            switch(name)
            {
                case "电影票":
                    P(Rose,"M4 13H60V26Q50 32 60 38V51H4V38Q14 32 4 26Z");
                    L(Milk,2.5,"M43 17V21M43 26V30M43 35V39M43 43V47M49 21V43");
                    P(Gold,"M25 20L29 27L38 29L32 35L33 43L25 39L17 43L18 35L12 29L21 27Z",1.7); break;
                case "漫画书":
                    P(Red,"M3 13Q18 7 32 15Q46 7 61 13V56Q45 50 32 58Q17 50 3 56Z");
                    P(Cream,"M7 10Q19 4 32 12Q45 4 57 10V50Q45 45 32 53Q18 46 7 50Z"); L(Caramel,2,"M32 13V51");
                    R(Sky,11,15,16,15,2,1.4); Heart(19,23,10,Red); R(Rose,37,27,15,16,2,1.4); Smile(44,34,.51);
                    L(Honey,2,"M12 36H26M12 41H21M38 16H51M38 21H47"); break;
                case "游戏会员":
                    P(Rose,"M16 17H48Q59 17 62 45Q61 60 50 55L41 44H23L14 55Q3 60 2 45Q5 17 16 17Z");
                    L(Ink,5,"M17 26V38M11 32H23"); E(Gold,45,28,4,4,1.6); E(Sky,52,36,4,4,1.6); Heart(32,34,9,Milk);
                    P(Gold,"M23 17L20 6L28 10L32 3L37 10L44 6L41 17Z",1.7); break;
                case "防晒霜":
                    R(Peach,17,42,30,17,4); P(Cream,"M11 5H53L47 48H17Z"); L(Peach,2.2,"M16 11H48");
                    E(Gold,32,29,10,10,1.6); L(Honey,2,"M32 17V15M20 29H18M44 29H46M23 20L21 18M41 20L43 18");
                    Smile(32,28,.56,true); break;
                case "鲜花":
                    P(Leaf,"M29 48Q4 44 5 25Q27 22 32 39Q41 18 59 24Q59 43 29 48Z");
                    Flower(21,23,15,Rose); Flower(42,19,15,Red); Flower(33,30,13,Cream);
                    P(Cream,"M10 29L32 39L55 29L38 51L41 59H24L27 51Z");
                    P(Red,"M32 47C13 34 16 58 32 51C48 59 52 35 32 47Z",1.8); E(Gold,32,49,4,4,1.5); break;
                case "抱枕":
                    P(Rose,"M8 8Q29 15 55 7Q49 31 57 56Q30 50 7 57Q14 31 8 8Z");
                    L(White,2,"M15 16L21 17M26 18H32M37 18L43 17M16 47L21 46M26 45H32M37 45L43 46");
                    Smile(32,31,1.28,true); Flower(49,15,9,Cream); break;
                case "台灯":
                    R(Gold,15,52,34,8,4); L(Ink,7,"M32 32V51"); L(Caramel,3,"M32 32V51");
                    E(Gold,32,33,11,10); L(Honey,2,"M46 34V46"); E(Red,46,46,3,3,1.4);
                    P(Rose,"M17 6H47L57 33Q51 39 45 33Q38 39 32 33Q24 39 18 33Q12 39 7 33Z");
                    Shine("M20 12L16 23"); Smile(33,21,.88); break;
                case "T 恤":
                    P(Sky,"M22 7L11 12L3 28L14 35L18 31L16 57H48L46 31L50 35L61 28L53 12L42 7Q32 19 22 7Z");
                    L(White,3,"M20 12Q32 25 44 12M20 51H44M8 26L14 30M50 30L56 26"); Heart(32,33,16,Red); break;
                case "围巾":
                    P(Rose,"M19 19H43L54 52L39 57L32 42L29 57L13 53Z");
                    L(Ink,2,"M16 54L15 58M21 55L20 60M26 56L25 61M41 57L43 61M46 55L48 59M51 54L53 57");
                    R(Red,6,8,52,23,10); L(Milk,2,"M15 12L13 25M22 11L20 28M39 11L41 28M47 11L49 25M10 19H53M17 44L29 47M39 47L48 44");
                    Flower(42,27,10,Cream); break;
                case "帽子":
                    P(Caramel,"M10 41Q8 11 31 11Q55 11 54 41Z"); R(Red,10,31,44,12,4);
                    P(Gold,"M3 42Q32 35 61 42Q63 54 32 53Q1 54 3 42Z"); Shine("M15 26Q17 18 24 17M11 45L23 43");
                    Flower(45,32,10,Cream); break;
                case "口红":
                    P(Red,"M22 32V11Q29 1 42 4V32Z"); P(Rose,"M22 11Q30 1 42 4Q35 14 22 11Z",1.6);
                    R(Gold,18,25,28,18,2); R(Glass,15,35,34,26,5); L(Gold,2,"M18 40H46"); Heart(32,50,12,Gold); Shine("M24 15V21"); break;
                case "钢笔":
                    P(Blue,"M12 39L42 7Q54 -2 60 16L25 51Z"); P(Gold,"M12 39L25 51L5 59Z");
                    L(Ink,1.7,"M6 58L15 49"); Dot(Ink,15,49,2); L(Gold,3,"M34 18L46 29M17 35L29 46");
                    L(Milk,2.7,"M52 12L36 29"); break;
                case "雨伞":
                    L(Ink,6,"M32 5V53Q40 64 46 52"); L(Gold,2.6,"M32 6V53Q40 64 46 52");
                    P(Rose,"M3 33Q5 9 32 9Q59 9 61 33Q52 25 45 34Q32 26 19 34Q12 25 3 33Z");
                    P(Cream,"M19 34Q19 17 32 9Q45 17 45 34Q32 26 19 34Z",1.5); Heart(32,23,10,Red); break;
                case "牛仔裤":
                    P(Blue,"M13 5H51L48 59H35L32 26L29 59H16Z"); L(Milk,2,"M15 13H49M15 22Q24 22 24 14M49 22Q40 22 40 14");
                    R(Sky,14,50,16,10,2); R(Sky,34,50,16,10,2); Dot(Gold,32,9,2.6); break;
                case "衬衫":
                    P(Cream,"M22 6L10 13L3 36L14 41L17 32L15 58H49L47 32L50 41L61 36L54 13L42 6Z");
                    L(Honey,1.6,"M32 20V56"); P(Sky,"M22 6H42L48 18L37 23L32 15L27 23L16 18Z");
                    for(int i=0;i<4;i++) Dot(Ink,32,25+8*i,1.55); Heart(41,31,9,Red); break;
                case "双肩包":
                    R(Caramel,21,3,22,21,8); R(Caramel,3,32,58,23,6); R(Leaf,9,12,46,47,12);
                    R(Gold,15,36,34,18,6); L(Honey,1.6,"M17 42H47M39 43V48"); Smile(32,25,.94); Shine("M15 22Q16 17 22 17"); break;
                case "机械键盘":
                    R(Peach,2,13,60,40,7); R(Cream,2,10,60,39,7);
                    for(int row=0;row<3;row++) for(int col=0;col<5;col++)
                        if (row<2 || col==0 || col==4) R(row==0?Rose:row==1?Sky:Gold,8+10*col,16+10*row,7.6,7,2,1.35);
                    R(Jade,18,36,27.5,7,2,1.35); break;
                case "健身月卡":
                    R(Plum,3,10,58,44,7); L(White,2,"M10 45H23M29 45H39M44 45H53"); L(Ink,5,"M12 28H52");
                    R(Gold,15,18,8,20,3); R(Gold,41,18,8,20,3); R(Cream,9,22,6,12,2); R(Cream,49,22,6,12,2); break;
                case "羽绒服":
                    P(Peach,"M21 8L9 15L2 41L12 46L16 36V58H48V36L52 46L62 41L55 15L43 8Z");
                    L(Honey,2,"M17 27H47M16 37H48M16 48H48M32 14V56M6 32L15 36M58 32L49 36");
                    P(Cream,"M32 13Q15 -1 14 11Q15 21 32 18Q49 21 50 11Q47 -1 32 13Z"); Dot(Gold,32,25,2.7); break;
                case "四件套":
                    R(Caramel,5,7,54,46,8); R(Cream,9,13,22,16,5); R(Cream,33,13,22,16,5); R(Rose,3,24,58,33,6);
                    R(Cream,3,24,58,10,4); Heart(21,46,12,Milk); Heart(44,46,12,Milk); break;
                case "行李箱":
                    R(Ink,14,53,9,9,4); R(Ink,41,53,9,9,4); L(Ink,4,"M22 20V4H42V20");
                    R(Sky,8,15,48,42,9); L(Blue,3,"M18 18V54M46 18V54"); R(Gold,34,22,15,10,2,1.5); Heart(25,40,16,Red); Shine("M12 29V24"); break;
                case "墨镜":
                    L(Ink,5,"M3 21H61M26 27Q32 22 38 27");
                    R(Glass,4,20,25,24,10); R(Glass,35,20,25,24,10); Shine("M10 32L16 26M15 35L21 29M41 32L47 26M46 35L52 29"); break;
                case "游戏机":
                    R(Cream,2,12,60,40,10); R(Sky,3,12,13,40,7); R(Red,48,12,13,40,7); R(Glass,18,17,28,30,4);
                    Heart(32,32,16,Rose); L(Ink,2.6,"M6 28H13M9.5 24V32"); Dot(Ink,54,26,3.3); Dot(Milk,54,38,2.4); break;
                case "好酒":
                    P(Leaf,"M14 6H25V20Q32 25 32 31V59H7V31Q7 25 14 20Z"); R(Red,12,3,15,10,3);
                    R(Cream,7,32,25,19,2); Heart(19,42,12,Red); L(Ink,3,"M48 44V59M40 59H56");
                    P(Rose,"M37 23H59Q62 44 48 44Q34 44 37 23Z"); L(White,2,"M39 30H57"); break;
                case "耳机":
                    L(Ink,10,"M10 39V26C10 -3 54 -3 54 26V39"); L(Gold,5.7,"M10 39V26C10 -3 54 -3 54 26V39");
                    R(Rose,3,29,17,25,8); R(Rose,44,29,17,25,8); R(Red,13,26,11,31,5); R(Red,40,26,11,31,5);
                    Shine("M16 13Q23 6 33 7M8 37V43M45 32V38"); break;
                case "手表":
                    R(Caramel,21,2,22,60,6); R(Gold,47,27,10,10,3); E(Gold,31,32,22,22); E(Cream,31,32,17,17,1.8);
                    L(Ink,3,"M31 20V32L41 36"); Dot(Red,31,32,3.1); Shine("M14 25Q16 19 22 16"); break;
                case "球鞋":
                    P(Red,"M7 50L10 11H26L34 29L55 37Q62 41 60 51Z");
                    P(Cream,"M6 43Q40 47 58 40Q63 45 59 53Q27 58 5 53Z");
                    L(Milk,3,"M22 22L31 19M26 28L35 25M31 34L40 31"); Heart(17,35,10,Milk); break;
                case "旅行":
                    P(Sky,"M3 26L59 5L42 57L28 38L18 49L15 33Z"); P(Cream,"M3 26L59 5L24 33L15 33Z");
                    P(Blue,"M18 49L24 33L57 7L28 38Z",1.6); Heart(40,35,11,Red); break;
                case "手机":
                    R(Glass,14,2,36,60,9); R(Sky,18,8,28,43,4,1.45); R(Cream,25,54,14,3,1.5,0);
                    R(White,21,17,21,16,6,1.45); Heart(31,25,12,Red); Shine("M23 44L27 40M28 45L35 38"); break;
                case "人体工学椅":
                    R(Blue,16,4,32,36,10); R(Sky,19,9,26,15,5); Heart(32,17,10,Milk);
                    L(Ink,4,"M31 43V54M14 57Q31 51 49 57M9 37V28H5M55 37V28H59"); R(Plum,9,34,46,11,5);
                    Dot(Ink,14,59,3); Dot(Ink,32,58,3); Dot(Ink,49,59,3); break;
                case "钻戒":
                    P(Gold,"M11 38A21 21 0 1 1 53 38A21 21 0 1 1 11 38Z M18 38A14 14 0 1 1 46 38A14 14 0 1 1 18 38Z");
                    P(Sky,"M10 16L19 4H45L54 16L32 36Z");
                    L(White,2,"M14 16H50M21 6L32 32L43 6M22 16L32 6L42 16M19 44Q21 50 27 52"); break;
                case "小车":
                    P(Red,"M4 48V33Q4 26 12 25L21 12Q30 6 44 12L52 25Q61 26 61 35V48Z");
                    P(Sky,"M17 25L24 15H42L47 25Z",1.7); L(Ink,2,"M32 16V25");
                    E(Glass,16,47,8,8); E(Glass,48,47,8,8); Dot(Cream,16,47,3.5); Dot(Cream,48,47,3.5);
                    E(Gold,12,33,5,3,1.4); E(Gold,52,33,5,3,1.4); Smile(32,34,.72,true); break;
                case "房子的首付":
                    R(Caramel,43,7,10,22,2); P(Cream,"M10 29L32 11L54 29V58H10Z");
                    P(Red,"M2 29L32 4L62 29L56 35L32 15L8 35Z"); R(Caramel,24,37,16,21,5);
                    Heart(32,28,12,Red); Dot(Gold,35,48,2); R(Leaf,3,48,16,10,5); R(Leaf,45,48,16,10,5); break;
                default:
                    R(Rose,9,20,46,39,7); R(Gold,5,13,54,14,5); R(Red,26,13,12,46,3); Flower(32,14,12,Cream); break;
            }
        }
    }
}
