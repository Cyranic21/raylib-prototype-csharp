using Raylib_cs;
using System.Numerics;
using static System.Formats.Asn1.AsnWriter;
// définition de la classe qui contient les differents rectangles à rattrapé le nombre de point qu'il rapporte, la forme du rectangle et sa vitesse de déplacement
public class Enemie
{
    public int point;
    public Rectangle rec;
    public int playerSpeed;
    public Color color;
    public Enemie(int point,Rectangle rec, int speed, Color color ) { this.point = point; this.rec = rec; playerSpeed = speed; this.color = color; }
}

// point d'entré du système
public class entré
{
    public static void Main(string[] args)
    {
        // définition de la taille de la fenêtre de jeu
        int screenWidth = 800;
        int screenHeight = 450;

        Raylib.InitWindow(screenWidth, screenHeight, "Mon jeu attrape les rectangles");
        Raylib.InitAudioDevice();

        // la musique de fond s'execute losque l'on appuis sur la touche espace 
        Sound space = Raylib.LoadSound("music.mp3");
        Sound bip = Raylib.LoadSound("beep.mp3");

        // image du joueur: ici le personnage sera constituer d'une texture (pour l'estétique ) et d'un rectangle de la couleur de l'arriere plan (car j'utilise la fonction CheckCollisionRecs pour détecter les collisions) qui se déplacent ensemble et positionner au même endroit
        Texture2D characterTexture = Raylib.LoadTexture("2.png");
        Rectangle enemie = new Rectangle(screenWidth / 2 - characterTexture.Width / 2, screenHeight - 2 * characterTexture.Height, 60, 60);
        float posX = screenWidth / 2 - characterTexture.Width / 2;
        float posY = screenHeight - 2 * characterTexture.Height;
        float vitesse = 4.0f;

        Raylib.SetTargetFPS(60);

        // instanciation des différents rectangles

        Enemie E1 = new Enemie(1, new Rectangle(20, 10, 60, 60), 2, Color.Orange);
        Enemie E2 = new Enemie(1, new Rectangle(700, 10, 60, 60), 2, Color.Pink);
        Enemie E3 = new Enemie(2, new Rectangle(650, 10, 60, 20), 5, Color.Green);
        Enemie E4 = new Enemie(2, new Rectangle(300, 10, 20, 60), 5, Color.DarkBlue);
        Enemie E5 = new Enemie(3, new Rectangle(200, 10, 20, 60), 10, Color.Gray);
        Enemie E6 = new Enemie(3, new Rectangle(500, 10, 60, 20), 10, Color.White);
        Enemie E7 = new Enemie(5, new Rectangle(750, 10, 20, 20), 15, Color.Black);
        Enemie E8 = new Enemie(10, new Rectangle(400, 10, 20, 20), 25, Color.Gold);

        List<Enemie> list = new List<Enemie>();
        list.Add(E1);
        list.Add(E2);
        list.Add(E3);
        list.Add(E4);
        list.Add(E5);
        list.Add(E6);
        list.Add(E7);
        list.Add(E8);

        //définition des paramètres du jeu
        int compteur = 0;
        double Chrono = 60.00;

        while (!Raylib.WindowShouldClose())
        {
            if (Chrono > 0) //si le chrono est positif et non nul le jeu continue
            {

                Chrono = Chrono - 0.016;

                //paramètre de déplacement du joueur (texure = rectangle)
                if (Raylib.IsKeyDown(KeyboardKey.Space)) Raylib.PlaySound(space);

                //le personnage se déplace avec les touches droites et gauches du clavier il ne peut allé ni en haut ni en bas
                if (Raylib.IsKeyDown(KeyboardKey.Right)) { enemie.X += vitesse; posX += vitesse; }
                if (Raylib.IsKeyDown(KeyboardKey.Left)) { enemie.X -= vitesse; posX -= vitesse; }

                // empécher le joueur (texxture + rectangle) de sortir de la fenêtre de jeu 
                if (enemie.X < 0) enemie.X = 0;
                if (enemie.X + characterTexture.Width > screenWidth) enemie.X = screenWidth - characterTexture.Width;
                if (enemie.Y < 0) enemie.Y = 0;
                if (enemie.Y + characterTexture.Height > screenHeight) enemie.Y = screenHeight - characterTexture.Height;
                if (posX < 0) posX = 0;
                if (posX + characterTexture.Width > screenWidth) posX = screenWidth - characterTexture.Width;
                if (posY < 0) posY = 0;
                if (posY + characterTexture.Height > screenHeight) posY = screenHeight - characterTexture.Height;

                // couleur de l'arriere plan
                Color EnemiColor = Color.SkyBlue;

                Raylib.BeginDrawing();

                Raylib.ClearBackground(EnemiColor);

                // pour chaqu'objet
                for (int i = 0; i < 8; i++)
                {
                    //définir la position de chaque objet
                    list[i].rec.Y += list[i].playerSpeed;
                    if (list[i].rec.Y > screenHeight)
                    {
                        list[i].rec.Y = 0;
                        list[i].rec.X += 50;
                    }

                    if (list[i].rec.X > screenWidth)
                    {
                        list[i].rec.X = 0;
                    }

                    // déssiner l'objet
                    Raylib.DrawRectangleRec(list[i].rec, list[i].color);

                    //si colision avec le rectangle du joueur augmenter le compteur
                    if (!Raylib.CheckCollisionRecs(list[i].rec, enemie))
                    {

                    }
                    else
                    {
                        EnemiColor = Color.DarkGreen;
                        Raylib.PlaySound(bip);
                        compteur += list[i].point;
                        list[i].rec.Y = 0;
                        list[i].rec.X += 50;
                    }

                }
                //variable de score
                string Score = "Score = " + compteur;

                // déssiner le joueur (texture + rectangle)
                Raylib.DrawRectangleRec(enemie, EnemiColor);
                Raylib.DrawTexture(characterTexture, (int)posX, (int)posY, Color.White);
                Raylib.DrawRectangle(10, screenWidth / 2 - characterTexture.Width / 2 + 25, 780, 5, Color.Red);

                //affichage du score et du chrono
                Raylib.DrawText(Score, 20, 15, 20, Color.Red);
                Raylib.DrawText($"Temps : {(int)Math.Round(Chrono)}", 20, 45, 20, Color.Red);
                Raylib.EndDrawing();

            } else // le temps est écoule
            {
                Raylib.BeginDrawing();

                Raylib.ClearBackground(Color.SkyBlue);

                // affichage du score final sur la page de fin 
                Raylib.DrawText("GAME OVER", screenWidth / 2 - 120, screenHeight / 2 - 60, 40, Color.Red);
                Raylib.DrawText($"Score final : {compteur}", screenWidth / 2 - 100, screenHeight / 2, 20, Color.Gray);
                Raylib.DrawTexture(characterTexture, (int)posX, (int)posY, Color.White);

                // Rejouer
                Raylib.DrawText("Appuyez sur Entrée pour rejouer", screenWidth / 2 - 160, screenHeight / 2 + 40, 20, Color.DarkGray);
                if (Raylib.IsKeyPressed(KeyboardKey.Enter))
                {
                    compteur = 0;
                    Chrono = 60.00;
                }

                Raylib.EndDrawing();
            }

        }

        Raylib.UnloadTexture(characterTexture);
        Raylib.CloseAudioDevice();
        Raylib.CloseWindow();




    }
}

