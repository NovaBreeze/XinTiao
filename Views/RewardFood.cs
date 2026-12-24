namespace XinTiao
{
    internal sealed partial class RewardIcon
    {
        private void Bowl(System.Windows.Media.Brush paint)
        {
            R(Cream,20,53,24,7,3);
            P(paint,"M5 29 H59 Q56 56 32 57 Q9 56 5 29Z");
            L(Milk,2,"M12 39Q14 45 19 48");
            R(Cream,3,26,58,8,4);
            Smile(33,43,.91);
        }

        private void Illustrate(string name)
        {
            switch(name)
            {
                case "棒棒糖":
                    L(Ink,8,"M32 40V60"); L(Cream,4,"M32 40V60");
                    E(Rose,32,24,22,22); L(Milk,4.6,"M12 23 C12 2 48 -3 49 22 C50 44 18 49 18 26 C18 10 42 10 41 24 Q40 33 31 31 Q25 29 30 24");
                    Shine("M17 13Q19 10 24 8"); Dot(White,28,7,1.7);
                    P(Red,"M32 47 C16 35 16 57 31 50 C46 59 49 36 32 47Z",1.8); E(Gold,32,48,3.6,3.6,1.4); break;
                case "纸巾":
                    P(Sky,"M5 32L14 22H50L59 32V51Q59 57 53 57H11Q5 57 5 51Z");
                    L(Ink,2,"M6 33H58 M19 27H45");
                    P(Cream,"M22 28Q22 18 15 13Q18 7 26 8T43 4Q51 10 43 18Q39 23 40 28Z");
                    L(Peach,2,"M39 10Q29 15 33 24"); Shine("M10 38V43"); Smile(33,43,1.07); break;
                case "气球":
                    L(Ink,2,"M32 43C45 48 18 55 30 62");
                    P(Red,"M32 43 C-8 22 15 -10 32 9 C50 -10 72 22 32 43Z M32 44L27 49H37Z");
                    Shine("M15 18Q15 11 21 10"); Dot(White,24,10,1.7); Smile(33,24,.85,true); break;
                case "辣条":
                    R(Red,10,6,12,43,5); R(Peach,25,2,12,41,5); R(Red,40,7,12,40,5);
                    L(Gold,2,"M14 13L17 11 M15 20L19 17 M29 9L33 7 M28 16L33 13 M46 14L49 12 M44 20L48 18");
                    P(Red,"M5 22L18 26L26 21L38 26L49 22L59 24L54 60H10Z");
                    L(Honey,2,"M12 55H53"); E(Gold,32,40,17,12,1.7); Smile(32,39,.97,true); break;
                case "烤肠":
                    L(Ink,8,"M9 56L32 33"); L(Caramel,4,"M9 56L32 33");
                    P(Red,"M13 49 Q3 41 11 26Q23 7 43 5Q56 4 59 16Q61 28 49 32Q34 35 29 46Q22 55 13 49Z");
                    L(Honey,3.4,"M18 18L26 24M27 12L34 18M37 8L42 13");
                    L(Gold,2.6,"M15 36L23 28L26 34L33 24L38 27L47 18L51 22");
                    Shine("M13 28L16 23M48 9Q53 9 54 14"); break;
                case "瓜子":
                    P(Cocoa,"M38 55Q25 35 52 13Q65 47 38 55Z"); L(Milk,3,"M41 49Q42 35 51 21");
                    P(Glass,"M29 58 Q7 47 21 4 Q50 38 29 58Z");
                    L(Cream,4,"M22 13Q21 40 28 52M28 19Q40 39 31 50"); Shine("M17 25V33"); break;
                case "汽水":
                    P(Sky,"M23 8 H41 L42 18 Q53 26 51 33 L49 52Q49 60 42 60 H22 Q15 60 15 52L13 33 Q11 26 22 18Z");
                    R(Red,20,4,24,9,3); L(Milk,1.6,"M24 7H36");
                    P(Cream,"M14 30Q32 34 50 30L49 48Q32 52 15 48Z",1.8); Smile(32,39,.85);
                    Shine("M18 27L24 21M20 53V55"); Dot(White,37,22,2); Dot(White,42,26,1.3); break;
                case "薯片":
                    P(Gold,"M9 7H55L52 17Q59 30 53 48L56 58H8L11 48Q5 30 12 17Z");
                    L(Honey,2,"M11 13H53M11 52H53"); E(Red,32,31,20,15,1.6);
                    P(Cream,"M15 31 Q17 14 35 22Q48 28 49 34Q37 50 15 31Z",1.7);
                    Smile(31,29,.74); Shine("M15 18H20M43 47H48"); break;
                case "包子":
                    P(Cream,"M7 30Q10 20 22 16Q16 9 25 10Q31 3 36 10Q48 6 43 17Q57 23 59 37Q61 55 33 56Q-2 55 7 30Z");
                    L(Caramel,2.4,"M16 28Q20 22 27 18M30 24L32 17M38 18L44 25"); Shine("M11 36L13 31"); Smile(33,37,1.14,true); break;
                case "茶叶蛋":
                    P(Caramel,"M32 3C46 3 56 26 55 40C54 66 10 67 9 40C8 25 18 3 32 3Z");
                    L(Honey,2,"M13 24L24 18L32 21L40 13L48 16M32 21L30 27M19 52L31 48L38 54L46 51");
                    Shine("M20 16Q22 11 28 9"); Smile(32,37,1.06); break;
                case "豆腐脑":
                    R(Cream,9,13,21,23,5); R(Cream,28,9,22,27,5); R(Cream,19,18,23,18,5); R(Cream,42,17,14,16,4);
                    Dot(Leaf,26,23,3); Dot(Red,37,18,2); Dot(Leaf,46,22,2.4); Bowl(Jade); break;
                case "烤冷面":
                    L(Ink,4,"M39 29L54 4M46 29L61 8");
                    L(Caramel,7,"M11 29Q14 5 22 25T35 23Q41 4 47 29");
                    L(Gold,4,"M11 29Q14 5 22 25T35 23Q41 4 47 29");
                    E(Leaf,17,17,8,4); E(Red,33,17,6,6); Bowl(Peach); break;
                case "雪糕":
                    R(Caramel,27,37,10,24,5); R(Rose,13,3,38,44,16);
                    P(Cocoa,"M13 22Q13 3 32 3Q51 3 51 19Q48 28 43 20Q41 15 37 22Q32 26 28 18Q17 27 13 22Z",1.7);
                    L(Milk,2,"M20 14L23 11M29 10L32 13M40 11L43 14"); Smile(32,32,.89); break;
                case "豆浆": case "奶茶": case "柠檬水":
                    bool tea = name=="奶茶", lemon = name=="柠檬水";
                    L(Ink,8,"M38 26L46 5"); L(Rose,4,"M38 26L46 5");
                    P(tea ? Caramel : lemon ? Gold : Cream,"M10 20H54L49 55Q48 60 42 60H22Q16 60 15 55Z");
                    R(tea ? Rose : lemon ? Leaf : Peach,7,15,50,10,5);
                    Shine("M13 19H29M17 29L18 37"); Smile(33,36,.95,lemon);
                    if (tea)
                    {
                        E(Cocoa,22,50,3.8,3.8,1.25); E(Cocoa,31,54,3.7,3.7,1.25);
                        E(Cocoa,37,47,3.8,3.8,1.25); E(Cocoa,43,53,3.5,3.5,1.25);
                    }
                    else if (lemon)
                    {
                        E(Gold,17,13,11,11); L(White,1.5,"M10 13H24 M17 6V20 M12 8L22 18 M22 8L12 18");
                        Dot(White,39,49,2); Dot(White,31,52,2.5);
                    }
                    else { E(Gold,28,51,5,3,1.4); E(Gold,38,52,4,3,1.4); }
                    break;
                case "油条":
                    R(Gold,12,5,18,51,8); R(Gold,32,9,18,51,8);
                    L(Honey,2,"M18 22L24 19M18 33L24 30M18 45L24 42M38 26L44 23M38 37L44 34M38 49L44 46");
                    Shine("M17 16Q17 10 22 10M37 20Q37 14 42 14"); break;
                case "咖啡":
                    E(Cream,49,34,12,13); E(White,50,34,6,7,1.7); E(Rose,30,53,27,6);
                    P(Cream,"M7 20H50L48 42Q46 53 29 53Q10 53 9 41Z"); E(Cocoa,28.5,20,21.5,8); Heart(28,21,13,Milk);
                    L(Caramel,2.8,"M21 10Q16 7 21 3M34 9Q29 6 35 2"); Smile(29,38,.96,true); break;
                case "煎饼果子":
                    P(Leaf,"M6 23Q1 5 19 12Q27 1 38 11Q53 4 55 21Z"); R(Red,12,14,43,12,5);
                    P(Gold,"M5 17L50 23L42 60H21Z"); P(Caramel,"M17 41L56 16L44 60H24Z");
                    L(Milk,2,"M17 24L26 26M39 38L48 31"); Dot(Milk,24,31,2); Dot(Milk,38,49,2); break;
                case "炒饭":
                    P(Cream,"M7 29Q4 18 14 18Q16 10 24 12Q33 2 41 12Q56 10 56 29Z");
                    Dot(Leaf,18,21,3); Dot(Red,26,17,3); Dot(Gold,34,22,3); Dot(Leaf,42,15,2); Dot(Peach,47,22,3); Bowl(Rose); break;
                case "汉堡":
                    R(Gold,7,37,50,19,8); R(Cocoa,5,32,54,13,6); P(Gold,"M6 30H58L40 45L26 36H7Z",1.7);
                    P(Leaf,"M4 29 Q8 21 16 24H48Q62 21 60 30Q55 38 46 32Q39 38 32 32Q23 39 15 32Q8 38 4 29Z");
                    P(Gold,"M6 26Q7 6 32 6Q57 6 58 26Z"); L(Milk,2.5,"M13 19L16 16M25 12L28 11M42 13L45 15M49 20H51"); Smile(32,18,.71); break;
                case "外卖":
                    R(Cream,6,19,52,38,10); R(Red,4,15,56,14,6); L(Ink,4,"M21 15V7H43V15");
                    L(Gold,2,"M10 21H25"); Smile(32,41,1.2); break;
                case "炸鸡":
                    P(Cream,"M33 40L41 33L54 46C63 44 65 56 57 56C56 65 45 63 46 55Z");
                    P(Caramel,"M46 35 Q45 51 31 47Q19 49 9 39Q0 32 7 22Q4 12 18 10Q26 0 36 10Q49 11 46 24Q52 29 46 35Z");
                    L(Gold,3,"M13 24L16 20M20 14L24 13M34 18L38 21"); Smile(26,31,.88,true); break;
                case "披萨":
                    P(Gold,"M7 16Q31 4 57 16L32 59Z"); P(Caramel,"M6 21Q0 12 13 9Q33 0 54 9Q64 13 58 21Q31 11 6 21Z");
                    E(Red,22,25,5,5,1.5); E(Red,40,24,5,5,1.5); E(Red,31,41,5,5,1.5); L(Leaf,3,"M29 29L32 26M38 35L40 32"); Shine("M14 12L21 10"); break;
                case "巧克力":
                    R(Cocoa,12,4,40,53,4); L(Ink,2,"M25 4V31M39 4V36M12 17H52");
                    Shine("M17 10H20M29 10H34M43 10H47"); P(Rose,"M10 26L25 30L32 24L41 29L54 24V59H10Z");
                    L(Milk,2,"M15 54H49"); Smile(32,40,1.05); break;
                case "水果":
                    L(Ink,4,"M31 20Q34 8 27 4"); P(Leaf,"M33 16Q34 4 50 5Q49 17 33 16Z");
                    P(Red,"M32 19Q49 8 57 25Q63 39 49 55Q41 63 32 58Q22 63 15 55Q0 38 8 23Q17 10 32 19Z");
                    Shine("M13 30Q14 24 20 22"); Dot(White,12,35,1.6); Smile(33,38,1.02); break;
                case "火锅":
                    R(Gold,2,31,60,10,4); P(Red,"M8 26H56Q55 57 32 57Q9 57 8 26Z"); E(Peach,32,26,24,9);
                    E(Cream,25,25,6,5,1.5); E(Leaf,40,25,7,4,1.4); L(Honey,2.7,"M22 14Q16 9 23 3M38 14Q32 8 39 3"); Smile(32,43,.91,true); break;
                case "烤肉":
                    L(Ink,6,"M7 58L55 5"); L(Caramel,3,"M7 58L55 5"); R(Cocoa,12,30,24,21,7);
                    P(Leaf,"M18 23L25 17L46 38L39 45Z"); R(Peach,29,11,24,21,7);
                    L(Honey,2,"M33 21L40 15M39 26L49 16"); Shine("M17 41L20 38M36 15L41 14"); break;
                case "自助餐":
                    R(Cream,8,29,48,26,11); P(Peach,"M5 35Q4 12 32 12Q60 12 59 35Z");
                    L(Milk,4,"M14 29L24 17M29 29L39 17M43 29L49 22"); Smile(32,44,.86); break;
                case "海鲜大餐":
                    P(Red,"M25 47Q18 61 32 57Q47 62 39 47Z");
                    P(Peach,"M19 39Q1 34 6 12L13 20L19 9Q28 19 23 29L32 40L42 29Q36 16 46 9L51 20L58 12Q64 32 47 39Z");
                    L(Ink,2,"M26 23Q30 10 23 5M37 23Q34 9 41 4"); E(Red,32,35,15,17); Smile(32,31,.82); L(Honey,2,"M23 42H41M26 47H38"); break;
                case "蛋糕":
                    R(Gold,8,27,48,30,6); L(Cream,5,"M11 49H53");
                    P(Cream,"M7 30Q6 17 17 21Q22 10 33 19Q42 11 48 21Q58 17 57 30Q54 39 47 31Q39 40 34 31Q26 40 20 31Q12 38 7 30Z");
                    E(Red,32,13,9,9); Shine("M28 12L31 9"); Smile(32,41,.91,true); break;
                default: DrawKeepsake(name); break;
            }
        }
    }
}
