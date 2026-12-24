using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace XinTiao
{
    // Coordinates in this file are in the original PNG's pixels, before desktop DPI scaling.
    // Each curl sits behind the stationary face; the lower fabric sits in front of the legs.
    internal sealed class LayeredPose
    {
        internal readonly string Key;
        internal readonly BitmapSource Art;
        internal readonly Rect Bounds;
        internal readonly Point EyeLine;
        internal readonly double HeadAngle;
        internal readonly bool WholeDrawing;
        private readonly Drawing _body, _left, _right, _hem, _cuff;
        private readonly Action<DrawingContext,double> _animateBody;
        private readonly Point _leftRoot, _rightRoot, _hemPivot;
        private readonly bool _hasArms;
        private readonly PageTurn _book;
        private Geometry _stationary;
        internal bool Reading { get { return _book != null; } }

        internal static double Ease(double p)
        {
            p = Math.Max(0, Math.Min(1, p));
            return p * p * (3 - 2 * p);
        }

        // A complete illustration uses a single silhouette. The frame lines up
        // her feet with idle without cropping props or resizing a raised leg.
        internal LayeredPose(string key, BitmapSource source, Rect frame, Point eyes, Drawing body = null,
                             Action<DrawingContext,double> animateBody = null)
        {
            Key = key;
            Art = source;
            Bounds = frame;
            EyeLine = eyes;
            WholeDrawing = true;
            _animateBody = animateBody;
            _body = body ?? new ImageDrawing(source, new Rect(0, 0, source.PixelWidth, source.PixelHeight));
            _body.Freeze();
        }

        internal LayeredPose(string key, BitmapSource source)
        {
            Key = key;
            Art = source;
            Bounds = new Rect(0, 0, source.PixelWidth, source.PixelHeight);
            _stationary = new RectangleGeometry(Bounds);
            switch (key)
            {
                case "Red-Idle":
                case "White-Idle":
                    EyeLine = new Point(313, 334); HeadAngle = 2;
                    _leftRoot = new Point(89, 426);
                    _rightRoot = new Point(535, 426);
                    _left = Curl("M-29 426 H122 Q186 490 101 574 L84 652 H-29Z",
                        "M-12 405 H143 L188 526 106 588 97 633 H-12Z");
                    _right = Curl("M652 424 H501 Q456 498 518 570 L539 652 H652Z",
                        "M644 405 H480 L448 520 523 584 526 633 H644Z");
                    _hemPivot = new Point(312, 762);
                    _hem = Hem("M40 680 H582 V817 H416 V736 H212 V817 H40Z",
                        "M44 650 H580 V809 H406 L395 791 H234 L222 809 H44Z", 650, 679);
                    break;
                case "Red-Work":
                    EyeLine = new Point(234, 261); HeadAngle = 13;
                    _leftRoot = new Point(65, 336);
                    _rightRoot = new Point(416, 336);
                    _left = Curl("M-27 338 H107 L130 435 60 536 H-27Z",
                        "M-8 322 H131 L147 449 75 522 H-8Z");
                    _right = Curl("M506 346 H372 L342 443 405 535 H506Z",
                        "M486 330 H352 L325 446 390 518 H486Z");
                    _hemPivot = new Point(230, 607);
                    _hem = Hem("M20 542 H440 V651 H321 V583 H149 V651 H20Z",
                        "M20 515 H440 V650 H317 L307 633 H154 L148 650 H20Z", 515, 540);
                    break;
                case "White-Work":
                    EyeLine = new Point(239, 301); HeadAngle = 5;
                    _leftRoot = new Point(66, 335);
                    _rightRoot = new Point(411, 330);
                    _left = Curl("M-28 338 H95 L115 503 54 572 H-28Z",
                        "M-8 322 H115 L130 500 70 554 H-8Z");
                    _right = Curl("M505 335 H382 L367 478 427 570 H505Z",
                        "M490 319 H368 L350 480 409 552 H490Z");
                    _hemPivot = new Point(236, 621);
                    _hem = Hem("M31 564 H446 V673 H328 V604 H145 V673 H31Z",
                        "M32 536 H447 V669 H328 L318 651 H151 L145 669 H32Z", 536, 562);
                    _book = new PageTurn(false);
                    break;
                case "White-Reward":
                    EyeLine = new Point(232, 292); HeadAngle = -4;
                    _book = new PageTurn(true);
                    _leftRoot = new Point(61, 361);
                    _rightRoot = new Point(443, 365);
                    _left = Curl("M-30 366 H70 L86 474 67 533 H-30Z",
                        "M-6 349 H84 L94 474 80 522 H-6Z");
                    _right = Curl("M534 364 H418 L388 490 450 545 H534Z",
                        "M520 345 H395 L381 497 421 527 H520Z");
                    break;
                case "Red-Greet":
                    EyeLine = new Point(265, 260); HeadAngle = 15;
                    _hasArms = true;
                    _leftRoot = new Point(92, 366);
                    _rightRoot = new Point(440, 358);
                    _left = Curl("M-28 370 H106 L107 464 60 518 H-28Z",
                        "M-5 351 H122 L125 469 68 506 H-5Z");
                    _right = Curl("M534 357 H384 L400 494 420 543 H534Z",
                        "M520 342 H362 L400 466 404 533 H520Z");
                    _hemPivot = new Point(233, 598);
                    _hem = Hem("M30 552 H430 V604 H331 V566 H133 V604 H30Z",
                        "M36 538 H425 V605 H333 L296 632 H165 L131 608 H36Z", 538, 551);
                    Cut(WavingArm.RedOpening);
                    break;
                case "White-Greet":
                    EyeLine = new Point(264, 271); HeadAngle = 13;
                    _hasArms = true;
                    _leftRoot = new Point(81, 340);
                    _rightRoot = new Point(444, 353);
                    _left = Curl("M-29 352 H98 L116 421 55 500 H-29Z",
                        "M-4 336 H121 L128 426 71 486 H-4Z");
                    _right = Curl("M548 355 H418 L407 479 440 528 H548Z",
                        "M534 337 H399 L399 488 420 513 H534Z");
                    Cut(WavingArm.WhiteOpening);
                    _cuff = Slice(Geometry.Parse("M273 400 Q300 358 328 373 L336 390 Q322 391 315 401 Q311 413 301 412 Q297 423 285 416 L278 411Z"), null);
                    break;
                case "White-Heart":
                    EyeLine = new Point(252, 266); HeadAngle = 1;
                    _leftRoot = new Point(71, 370);
                    _rightRoot = new Point(425, 350);
                    _left = Curl("M-28 376 H117 L129 458 60 532 H-28Z",
                        "M-6 360 H130 L143 458 76 518 H-6Z");
                    _right = Curl("M525 347 H394 L377 459 442 546 H525Z",
                        "M507 332 H376 L362 462 421 534 H507Z");
                    _hemPivot = new Point(251, 622);
                    _hem = Hem("M20 572 H462 V667 H340 V593 H149 V667 H20Z",
                        "M20 547 H462 V657 H341 L324 651 H162 L149 657 H20Z", 547, 571);
                    break;
                case "Red-Heart":
                case "Red-Reward":
                    EyeLine = key == "Red-Heart" ? new Point(251, 255) : new Point(264, 269);
                    HeadAngle = key == "Red-Heart" ? 16 : 18;
                    _rightRoot = new Point(433, 348);
                    _right = Curl("M535 350 H394 L358 430 416 531 H535Z",
                        "M525 334 H372 L348 435 394 516 H525Z");
                    _leftRoot = new Point(62, 367);
                    _left = Curl("M-29 370 H68 L71 477 44 514 H-29Z",
                        "M-8 357 H74 L80 477 56 501 H-8Z");
                    break;
                case "White-Rest":
                    EyeLine = new Point(265, 274); HeadAngle = 12;
                    _leftRoot = new Point(82, 332);
                    _rightRoot = new Point(453, 347);
                    _left = Curl("M-26 344 H107 L107 420 49 509 H-26Z",
                        "M-5 330 H117 L125 426 62 497 H-5Z");
                    _right = Curl("M560 347 H414 L400 477 482 513 V562 H560Z",
                        "M547 333 H400 L385 478 479 510 V554 H547Z");
                    break;
            }
            _body = Slice(_stationary, null);
            _stationary = null;
        }

        private Drawing Slice(Geometry clip, Brush opacity)
        {
            var part = new DrawingGroup { ClipGeometry = clip, OpacityMask = opacity };
            part.Children.Add(new ImageDrawing(Art, Bounds));
            part.Freeze();
            return part;
        }

        private void Cut(Geometry hole)
        {
            _stationary = Geometry.Combine(_stationary, hole, GeometryCombineMode.Exclude, null);
        }

        private Drawing Curl(string opening, string overlap)
        {
            // Keep a strip under the moving lock so a swing cannot reveal the desktop
            // at the root or along the arm. The outside edge remains free to travel.
            var hole = Geometry.Parse(opening);
            var rim = hole.GetWidenedPathGeometry(new Pen(Brushes.Black, 31));
            Cut(Geometry.Combine(hole, rim, GeometryCombineMode.Exclude, null));
            return Slice(Geometry.Parse(overlap), null);
        }

        private Drawing Hem(string opening, string overlap, double top, double lower)
        {
            Cut(Geometry.Parse(opening));
            var feather = new LinearGradientBrush(Colors.Transparent, Colors.Black, new Point(0, top), new Point(0, lower - 7));
            feather.MappingMode = BrushMappingMode.Absolute;
            return Slice(Geometry.Parse(overlap), feather);
        }

        private static void Pivot(DrawingContext dc, Drawing layer, Point pivot, double angle)
        {
            if (layer == null) return;
            dc.PushTransform(new RotateTransform(angle, pivot.X, pivot.Y));
            dc.DrawDrawing(layer);
            dc.Pop();
        }

        internal void Paint(DrawingContext dc, double time, double age, double hair, double fabric)
        {
            if (_animateBody != null) { _animateBody(dc,age); return; }
            if (WholeDrawing) { dc.DrawDrawing(_body); return; }
            // Periods and phase lag differ between locks and cloth. Only the tips are free.
            double drift = 2.85 * Math.Sin(time * 2.02) + .83 * Math.Sin(time * 3.37 + .6);
            double lift = 1.05 * Math.Sin(time * 2.68 - .55);
            Pivot(dc, _left, _leftRoot, drift + lift + hair);
            Pivot(dc, _right, _rightRoot, 2.9 * Math.Sin(time * 2.02 - .49) - lift + hair);
            dc.DrawDrawing(_body);
            Pivot(dc, _hem, _hemPivot, 1.52 * Math.Sin(time * 2.02 - 1.03) + .46 * Math.Sin(time * 3.36) + fabric);
            if (_hasArms) WavingArm.Paint(dc, Key == "Red-Greet", age);
            if (_cuff != null) dc.DrawDrawing(_cuff);
            if (_book != null) _book.Paint(dc, age);
        }
    }
}
