using System;
using System.Windows;
using System.Windows.Media;

namespace Nami {
    // The heel, pillow and resting wrist stay planted. Articulated layers overlap
    // at the seams so that breathing never opens a line to the desktop.
    internal sealed class Repose {
        readonly ImageSource artwork;
        static readonly Rect original = new Rect(0,0,512,512);
        static readonly Geometry curls=Art.Shape(
            "M264 203 L305 206 L323 193 L396 172 L462 172 L490 244 L483 324 L455 308 L447 303 " +
            "L435 296 L413 299 L395 284 Q384 244 343 258 L323 260 L292 271 Z");
        static readonly Geometry tail=Art.Shape(
            "M340 381 C354 368 380 368 400 364 Q437 355 425 320 L412 291 " +
            "L436 294 L446 302 L454 307 L461 314 Q489 332 482 391 L455 452 H340 Z");
        static readonly Geometry baseLayer=Art.Shape(
            "M12 254 L56 254 L77 279 L97 286 L143 286 L195 281 L228 290 " +
            "L265 270 L303 264 L322 265 Q331 250 346 258 " +
            "C370 243 398 258 396 285 Q405 294 414 293 L426 303 " +
            "Q446 349 406 364 Q397 368 386 369 Q359 375 355 391 " +
            "L358 401 Q358 419 348 431 L345 455 H7 Z");
        static readonly Geometry arm=Art.Shape(
            "M230 340 L247 309 L257 292 L300 265 L312 256 " +
            "Q311 248 335 254 Q345 252 344 260 Q332 259 328 271 " +
            "C334 283 319 305 304 317 Q296 324 286 330 Q269 338 264 349 L240 345 Z");
        static readonly Geometry frontHand=Art.Shape(
            "M160 350 Q173 346 195 359 L229 368 L236 362 Q242 354 236 334 " +
            "C235 324 226 320 219 326 Q208 325 204 330 Q189 325 175 327 " +
            "C164 329 161 336 168 344 Z");
        static readonly Geometry ear=Art.Shape(
            "M255 140 L275 118 L316 127 L360 129 L355 190 L323 191 " +
            "Q318 197 311 201 L302 206 Q294 208 282 208 L263 188 Z");
        static readonly Geometry head=Art.Shape(
            "M63 265 L46 211 L59 180 L97 128 L110 121 L119 122 L129 122 " +
            "L136 105 L180 90 L253 96 L271 142 Q268 150 263 151 " +
            "Q283 166 271 180 Q292 201 297 227 C302 254 310 274 284 294 " +
            "C274 300 259 304 269 316 C262 322 251 318 247 314 Q232 314 226 322 " +
            "Q214 325 204 329 Q181 323 167 334 Q144 329 129 331 " +
            "Q116 322 102 318 Q93 316 88 306 Q71 307 50 304 L35 296 L34 289 Q53 287 66 265 Z");
        static readonly Geometry tuft=Art.Shape(
            "M22 185 L30 91 H137 L141 111 Q133 113 134 119 Q139 132 132 141 " +
            "Q131 125 116 120 L101 124 L70 146 L53 181 Z");
        static readonly Brush hair=Art.Ink("#3A4F8C"), sleeve=Art.Ink("#273768"),
            skin=Art.Ink("#FFEDE2"), fluke=Art.Ink("#3E5998");
        static readonly Brush pillow=Art.Ink("#E9E5EE");
        static readonly Geometry pillowSeam=Art.Shape("M35 293 Q43 281 63 274 L69 298 L42 300 Z");
        static readonly Geometry overlap=Art.Shape(
            "M171 315 L226 300 L239 314 Q230 317 226 323 Q211 324 205 330 Q191 325 171 329 Z");
        static readonly Geometry shoulder=Art.Shape(
            "M228 330 L247 309 L307 281 L296 318 L268 336 L240 344 Z");
        static readonly Geometry tailRoot=Art.Shape(
            "M339 396 L411 300 L430 296 Q449 300 451 309.5 L445 318 L431 365 L364 411 L351 417 Z");
        static readonly Geometry seam=Art.Shape(
            "M270 182 L293 182 Q316 192 331 192 L317 207 L301 212 L282 218 Z");
        static readonly Geometry frill=Art.Shape(
            "M304 268 Q349 229 394 248 L420 283 Q432 288 443 302 L434 305 L323 297 Z");
        static readonly Brush skyBlue=Art.Ink("#2D467F");
        public Repose(Atlas atlas){artwork=atlas.Frames[(int)Cel.Sleep];}
        void Part(DrawingContext d,Geometry piece) {
            d.PushClip(piece);
            d.DrawImage(artwork,original);
            d.Pop();
        }
        void Pivot(DrawingContext d,Geometry piece,double x,double y,double degrees) {
            d.PushTransform(new RotateTransform(degrees,x,y));
            Part(d,piece);d.Pop();
        }
        static double Breath(double t) {
            // Ease into a shorter inhalation and a long, soft release.
            double phase=t*1.49+.093*Math.Sin(t*.73);
            double b=.5-.5*Math.Cos(phase+.25*(1-Math.Cos(phase)));
            return b*(.90+.10*Math.Cos(.63*t));
        }
        public void Draw(DrawingContext d,double t) {
            double air=Breath(t), neck=Breath(t-.16), lag=Breath(t-.40);
            double twitch=Math.Pow(.5+.5*Math.Cos(.85*t+2.6),16)*Math.Sin(8.1*t);
            d.PushTransform(new TranslateTransform(-244,-442));
            d.DrawGeometry(hair,null,seam);
            d.DrawGeometry(skyBlue,null,frill);
            Pivot(d,curls,426,296,2.22*lag+.38*Math.Sin(2.08*t));
            d.DrawGeometry(fluke,null,tailRoot);
            Pivot(d,tail,430,294,1.65*Breath(t-.52)+.53*twitch);
            Part(d,baseLayer);

            d.DrawGeometry(pillow,null,pillowSeam);
            d.DrawGeometry(sleeve,null,shoulder);
            Pivot(d,arm,212,343,-1.82*air);
            d.DrawGeometry(skin,null,overlap);

            d.PushTransform(new TranslateTransform(-.42*neck,-1.02*neck));
            d.PushTransform(new RotateTransform(-2.25*neck,161,328));
            d.DrawEllipse(hair,null,new Point(279,200),17,18);
            Pivot(d,ear,268,162,1.85*(lag-.5)+4.2*twitch);
            Part(d,head);

            Pivot(d,tuft,132,129,3.35*Math.Sin(1.49*t-.95)+1.75*twitch);
            d.Pop();d.Pop();
            Part(d,frontHand);
            d.Pop();
        }
    }
}

