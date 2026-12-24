using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace XinTiao
{
    // The two tap sheets have different lighting. Match the brown ramps to the
    // original standing pose once when caching a cel, before drawing any effects.
    internal static class TapHair
    {
        // Source red, target red, green offset, blue offset. Use red as the
        // common index so the painted strand detail survives the colour change.
        private static readonly int[,] Shared = Ramp(new int[,] {
            {0,0,0,0}, {54,51,-1,1}, {70,62,-2,1}, {86,74,-3,0}, {100,88,-3,0},
            {112,98,-4,-1}, {121,104,-6,-2}, {135,112,-8,-4}, {155,132,-9,-6},
            {187,154,-16,-11}, {214,179,-17,-12}, {234,210,-11,-7}, {248,243,-4,-5}, {255,253,-3,-6}
        });
        private static readonly int[,] Exclusive = Ramp(new int[,] {
            {0,0,0,0}, {63,54,-1,1}, {76,62,-2,1}, {84,68,-4,0}, {99,80,-5,-1},
            {107,89,-5,0}, {116,98,-6,-2}, {125,103,-8,-3}, {146,116,-13,-6},
            {165,130,-17,-9}, {190,145,-22,-14}, {215,161,-26,-17}, {233,185,-26,-17},
            {248,238,-8,-4}, {255,253,-3,-3}
        });

        private static int[,] Ramp(int[,] stops)
        {
            var table = new int[256,3];
            for (int i = 1; i < stops.GetLength(0); i++)
            {
                int start = stops[i-1,0], end = stops[i,0];
                for (int r = start; r <= end; r++)
                {
                    double f = (r-start)/(double)(end-start);
                    for (int c = 0; c < 3; c++)
                        table[r,c] = (int)Math.Round(stops[i-1,c+1]*(1-f) + stops[i,c+1]*f);
                    table[r,0] -= r;
                }
            }
            return table;
        }

        // Silhouettes in the tap sheet's original pixel coordinates.
        // Protect the face (including brows and lashes), hands, dress and props.
        // Their brown ink is indistinguishable from the hair by colour alone.
        private static readonly Dictionary<string, string[]> Protect = new Dictionary<string, string[]>
        {
            { "Shy", new[] {
                "M108 185L110 163L126 149Q142 140 159 116Q186 74 220 84Q261 90 258 152L256 179L255 204L268 226L254 239L256 253Q246 262 237 253L238 236L212 244L157 239L122 208L106 207Z",
                "M119 194Q127 187 151 208L168 228L191 224Q219 209 236 219L234 240L217 248Q228 274 214 295Q260 313 286 348V512H56V348Q81 320 124 294Q103 277 128 235L116 219Z"
            } },
            { "Peace", new[] {
                "M99 159L118 136L144 101Q176 57 220 81Q254 94 248 159Q244 185 261 212L246 231L245 250Q235 256 225 249L225 229Q160 242 119 210L118 222L101 223L99 215Z",
                "M48 245L54 180L75 173L80 149L94 151L96 165L110 160L117 174L100 202L89 224L136 218L181 226L210 237Q226 283 243 296Q281 295 271 336L279 365V512H51V350L116 289L110 258L62 258Z"
            } },
            { "Butterfly", new[] {
                "M95 173L106 144Q127 131 148 102Q181 62 221 88Q249 109 242 165L249 196L264 222L247 239L246 255L238 261L228 256L228 240Q162 254 113 210L109 219L93 218Z",
                "M25 210L71 209Q85 212 109 245L134 229L178 235L215 245L217 311L268 349L282 370V512H52V354L125 296L119 281L88 286L66 254L24 247Z"
            } },
            { "Blossom", new[] {
                "M96 167L113 138Q125 131 149 101Q178 58 221 75Q263 89 255 145Q253 179 262 200L246 230L182 240L107 210Z",
                "M27 154L63 148L80 144L90 173L138 212L184 218L224 220L282 189L303 166L335 184L334 213L295 221L207 267L204 288Q266 301 291 330V512H37V320Q72 295 123 281L125 249L74 195L27 194Z"
            } },
            { "Strawberry", new[] {
                "M159 188L178 165Q204 139 223 108Q260 68 301 100Q330 120 328 178L342 216L330 239L329 256L321 263L311 259L310 241Q253 267 185 230L176 231L161 229Z",
                "M184 262L196 254L268 243L298 258L306 282L295 317Q350 342 371 370V548H106V368Q156 338 193 315Z"
            } },
            { "Paw", new[] {
                "M130 165Q167 144 195 100Q228 65 267 95Q303 119 296 187L301 229L282 252L226 252Q176 248 142 213Z",
                "M65 188Q90 149 129 164L157 192L148 222L141 249L159 245L222 238L250 225L287 241L298 270L287 292L263 309L254 318Q299 330 338 366V548H75V376Q115 337 150 312L149 286L109 288L98 253L64 223Z"
            } },
            { "Cheer", new[] {
                "M117 168L132 149Q144 136 170 99Q207 61 247 92Q283 114 277 167L279 197L293 231L278 244L276 260L259 261L257 241Q204 261 162 241L116 209Z",
                "M0 151L60 156L168 204L169 244L139 248L85 256L40 272H0Z",
                "M103 269L110 244L133 238L149 263L161 254L188 243L246 256L249 266Q266 252 280 264Q294 275 265 329L312 378V548H61V377Q111 340 154 319L153 307Q112 334 109 291Z"
            } },
            { "Dandelion", new[] {
                "M151 193L162 157Q191 143 212 112Q244 70 282 94Q317 112 312 173L314 203L331 235L315 257L315 276L295 276L292 256Q219 282 161 216Z",
                "M124 223Q128 190 169 198L190 219L179 257L168 270L177 291L190 258L235 250L285 260L303 313L350 340L355 362L374 386V565H98V389L170 337L147 329L132 291L143 263Z",
                "M308 92L332 89Q351 62 366 96Q395 98 383 128L393 162L371 164L362 177L339 156L309 143Z"
            } },
            { "Bunny", new[] {
                "M123 199L127 180L146 156L181 116Q218 70 259 97Q302 126 293 190L306 235L292 254L292 273L272 275L270 252L206 261L122 218Z",
                "M75 302L85 255L116 218Q150 197 184 217L211 251L261 257L267 296L247 313L247 327Q284 346 317 382L344 401V565H66V384L121 347L126 318L119 297L107 309L86 310Z",
                "M288 93L308 91L332 74Q356 78 350 100Q377 98 369 137L372 161L349 163L342 180L321 151L291 149Z"
            } },
            { "Wish", new[] {
                "M108 226L122 190Q140 159 154 113Q182 68 227 84Q253 93 277 143L287 192L290 235L281 242L272 235Q224 271 152 252L148 271L130 272L128 253L108 241Z",
                "M110 314L147 269L161 257L221 251L248 251L298 226L318 207L314 173L325 131L372 117L407 123L392 218L351 220L340 251L311 277L302 270L250 306L250 329Q297 353 338 389V565H72V373L138 349Z",
                "M250 92L265 88L281 64L308 75L328 103L336 133L321 135L320 156L291 150L283 135L263 133Z"
            } }
        };

        private static readonly Dictionary<string, string> Flowers = new Dictionary<string, string>
        {
            { "White-Shy", "M254 95L272 88L296 73L324 88L332 147L315 148L307 164L281 146L258 134Z" },
            { "White-Peace", "M243 86L266 79L285 69L311 84L321 146L300 148L295 162L275 153L269 134L246 134Z" },
            { "White-Butterfly", "M236 92L260 82L282 74L310 92L315 151L295 151L289 166L270 157L264 144L240 141Z" },
            { "White-Blossom", "M246 74L267 69L285 53L319 71L328 133L306 132L299 146L278 134L273 121L248 118Z" }
        };

        private static int[] Exclusions(int width, int height, string[] shapes, string key)
        {
            var visual = new DrawingVisual();
            using (var dc = visual.RenderOpen())
            {
                string flower;
                if (Flowers.TryGetValue(key, out flower)) ProtectShape(dc, flower);
                foreach (string path in shapes) ProtectShape(dc, path);
            }
            var mask = new RenderTargetBitmap(width,height,96,96,PixelFormats.Pbgra32);
            mask.Render(visual);
            var pixels = new int[width*height];
            mask.CopyPixels(pixels,width*4,0);
            return pixels;
        }

        private static void ProtectShape(DrawingContext dc, string path)
        {
            var area = Geometry.Parse(path);
            // Fade out the grade just outside the contour, especially near the hairline.
            for (int i = 3; i > 0; i--)
            {
                dc.PushOpacity(.26);
                dc.DrawGeometry(null, new Pen(Brushes.White, 3*i) { LineJoin = PenLineJoin.Round }, area);
                dc.Pop();
            }
            dc.DrawGeometry(Brushes.White, null, area);
        }

        internal static BitmapSource Shade(string key, BitmapSource source)
        {
            string[] shapes;
            if (!Protect.TryGetValue(key.Substring(key.IndexOf('-')+1), out shapes)) return source;
            int w = source.PixelWidth, h = source.PixelHeight;
            bool shared = h == 512;
            var colors = shared ? Shared : Exclusive;
            var excluded = Exclusions(w,h,shapes,key);
            if (source.Format != PixelFormats.Bgra32)
                source = new FormatConvertedBitmap(source, PixelFormats.Bgra32, null, 0);
            var pixels = new int[w*h];
            source.CopyPixels(pixels,w*4,0);
            // The later sheet has a broad orange reflection on the temples.
            // Taper it off above and below, retaining the golden crown highlight.
            for (int y = 0; y < h; y++)
            {
                double band = Math.Max(0,Math.Min(1,Math.Min((y-65)/42.0,(h*.46-y)/52.0)));
                double strength = band * (shared ? .5 : 1);
                for (int x = 0; x < w; x++)
                {
                    int i = y*w+x, pixel = pixels[i];
                    if ((pixel >> 24) != -1 || excluded[i] == -1) continue;
                    int r = (pixel >> 16) & 255, g = (pixel >> 8) & 255, b = pixel & 255;
                    // White lace and the warm antialiased sticker rim are neutral.
                    if (r <= g || g < b || r-g > 112 || r-b <= 20 || b > 185) continue;
                    double weight = Math.Min(1,(r-b-20)/13.0) * (1-(excluded[i]&255)/255.0);
                    if (weight == 0) continue;
                    double trim = strength * (.032 + Math.Max(0,r-110) * (x < w/2 ? .00095 : .00014));
                    int red = (int)Math.Round(r + weight * (colors[r,0] - r*trim));
                    int green = (int)Math.Round(g + weight * (colors[r,1] - g*trim));
                    int blue = (int)Math.Round(b + weight * (colors[r,2] - b*trim));
                    pixels[i] = (-1 << 24) | red << 16 | Math.Max(0,green) << 8 | Math.Max(0,blue);
                }
            }
            var result = BitmapSource.Create(w,h,source.DpiX,source.DpiY,PixelFormats.Bgra32,null,pixels,w*4);
            result.Freeze();
            return result;
        }
    }
}
