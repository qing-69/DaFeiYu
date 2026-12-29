using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;

namespace Nami
{
    internal enum CharacterId { Fish, Cat, Claude, Dragon }

    internal sealed class State
    {
        public bool Pinned = true, Motion = true, Bubbles = true, Wander = false;
        public int Size = 1, Pose = 0;
        public const int DefaultIdleMinutes = 5;
        internal static readonly int[] IdleChoices = { 1, 5, 10, 30, 0 };
        public int IdleMinutes = DefaultIdleMinutes;
        public double X = double.NaN, Y = double.NaN;
        public CharacterId Character = CharacterId.Claude;
        public bool Cat
        {
            get { return Character == CharacterId.Cat; }
            set { Character = value ? CharacterId.Cat : CharacterId.Fish; }
        }
        public bool Claude { get { return Character == CharacterId.Claude; } }
        public bool Dragon { get { return Character == CharacterId.Dragon; } }
        string fishName = DefaultName, catName = DefaultCatName;
        string claudeName = DefaultClaudeName, dragonName = DefaultDragonName;
        public string PetName
        {
            get { return Dragon ? dragonName : Claude ? claudeName : Cat ? catName : fishName; }
            set
            {
                if (Dragon) dragonName = NameOrDefault(value, DefaultDragonName);
                else if (Claude) claudeName = NameOrDefault(value, DefaultClaudeName);
                else if (Cat) catName = NameOrDefault(value, DefaultCatName);
                else fishName = NameOrDefault(value, DefaultName);
            }
        }

        internal const string DefaultName = "大肥鱼";
        internal const string DefaultCatName = "哈基米";
        internal const string DefaultClaudeName = "克劳德";
        internal const string DefaultDragonName = "鸡屁股";
        const string FileName = "settings.xml";
        static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;

        public static string PrepareFolder(string root)
        {
            string folder = Path.Combine(root, "DaFeiYuPet");
            if (File.Exists(Path.Combine(folder, FileName))) return folder;
            // Keep the prior window position and display preferences, never the old nickname.
            foreach (string legacy in new[] { "XiaolanPetLive", "XiaolanPet" })
            {
                string previous = Path.Combine(root, legacy);
                if (!File.Exists(Path.Combine(previous, FileName))) continue;
                var preferences = Load(previous);
                preferences.fishName = DefaultName;
                preferences.Save(folder);
                break;
            }
            return folder;
        }

        static string NameOrDefault(string name, string fallback)
        {
            if (string.IsNullOrWhiteSpace(name)) return fallback;
            name = name.Trim();
            if (name.Length > 256) return fallback;
            foreach (char c in name) if (char.IsControl(c)) return fallback;
            try { XmlConvert.VerifyXmlChars(name); }
            catch (XmlException) { return fallback; }
            var text = new StringInfo(name);
            return text.LengthInTextElements > 32 ? text.SubstringByTextElements(0, 32) : name;
        }

        static bool Flag(XmlElement e, string key, bool fallback)
        {
            bool value;
            return bool.TryParse(e.GetAttribute(key), out value) ? value : fallback;
        }

        static int Choice(XmlElement e, string key, int max, int fallback)
        {
            int value;
            return int.TryParse(e.GetAttribute(key), NumberStyles.Integer, Invariant, out value)
                && value >= 0 && value <= max ? value : fallback;
        }

        static bool Position(double x, double y)
        {
            // Negative coordinates are valid on monitors to the left or above.
            return Math.Abs(x) <= 1000000 && Math.Abs(y) <= 1000000;
        }

        static bool StorageError(Exception e)
        {
            return e is IOException || e is UnauthorizedAccessException || e is XmlException
                || e is ArgumentException || e is NotSupportedException || e is System.Security.SecurityException;
        }

        public static State Load(string folder)
        {
            if (string.IsNullOrWhiteSpace(folder)) return new State();
            try
            {
                var options = new XmlReaderSettings {
                    DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null, MaxCharactersInDocument = 16384
                };
                var doc = new XmlDocument { XmlResolver = null };
                using (var file = File.OpenRead(Path.Combine(folder, FileName)))
                using (var reader = XmlReader.Create(file, options)) doc.Load(reader);
                var e = doc.DocumentElement;
                var s = new State();
                if (e == null || e.Name != "pet") return s;
                // Existing settings store the fish nickname in "name".
                s.fishName = NameOrDefault(e.GetAttribute("name"), DefaultName);
                s.catName = NameOrDefault(e.GetAttribute("catName"), DefaultCatName);
                s.claudeName = NameOrDefault(e.GetAttribute("claudeName"), DefaultClaudeName);
                s.dragonName = NameOrDefault(e.GetAttribute("dragonName"), DefaultDragonName);
                switch (e.GetAttribute("character").ToLowerInvariant())
                {
                    case "fish": s.Character = CharacterId.Fish; break;
                    case "cat": s.Character = CharacterId.Cat; break;
                    case "claude": s.Character = CharacterId.Claude; break;
                    case "dragon": s.Character = CharacterId.Dragon; break;
                    // v2.2 used "cat". Earlier settings open as the cat on upgrade.
                    default: s.Cat = Flag(e, "cat", true); break;
                }
                s.Pinned = Flag(e, "pinned", s.Pinned);
                s.Motion = Flag(e, "motion", s.Motion);
                s.Bubbles = Flag(e, "bubbles", s.Bubbles);
                s.Wander = Flag(e, "wander", s.Wander);
                s.Size = Choice(e, "size", 2, s.Size);
                int delay=Choice(e, "idleMinutes", 30, DefaultIdleMinutes);
                s.IdleMinutes=Array.IndexOf(IdleChoices,delay)>=0 ? delay : DefaultIdleMinutes;
                s.Pose = Choice(e, "pose", 3, s.Pose);
                double x, y;
                if (double.TryParse(e.GetAttribute("x"), NumberStyles.Float, Invariant, out x)
                    && double.TryParse(e.GetAttribute("y"), NumberStyles.Float, Invariant, out y)
                    && Position(x, y))
                {
                    s.X = x;
                    s.Y = y;
                }
                return s;
            }
            catch (Exception e) { if (!StorageError(e)) throw; return new State(); }
        }

        public bool Save(string folder)
        {
            if (string.IsNullOrWhiteSpace(folder)) return false;
            string temp = null;
            try
            {
                Directory.CreateDirectory(folder);
                string path = Path.Combine(folder, FileName);
                temp = Path.Combine(folder, Guid.NewGuid().ToString("N") + ".tmp");
                using (var file = new FileStream(temp, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                {
                    using (var w = XmlWriter.Create(file, new XmlWriterSettings { Encoding = new UTF8Encoding(false) }))
                    {
                        w.WriteStartElement("pet");
                        w.WriteAttributeString("name", fishName);
                        w.WriteAttributeString("catName", catName);
                        w.WriteAttributeString("claudeName", claudeName);
                        w.WriteAttributeString("dragonName", dragonName);
                        w.WriteAttributeString("character", Character.ToString().ToLowerInvariant());
                        w.WriteAttributeString("cat", XmlConvert.ToString(Cat));
                        w.WriteAttributeString("pinned", XmlConvert.ToString(Pinned));
                        w.WriteAttributeString("motion", XmlConvert.ToString(Motion));
                        w.WriteAttributeString("bubbles", XmlConvert.ToString(Bubbles));
                        w.WriteAttributeString("wander", XmlConvert.ToString(Wander));
                        w.WriteAttributeString("size", XmlConvert.ToString(Size));
                        w.WriteAttributeString("idleMinutes", XmlConvert.ToString(IdleMinutes));
                        w.WriteAttributeString("pose", XmlConvert.ToString(Pose));
                        if (Position(X, Y))
                        {
                            w.WriteAttributeString("x", XmlConvert.ToString(X));
                            w.WriteAttributeString("y", XmlConvert.ToString(Y));
                        }
                        w.WriteEndElement();
                    }
                    file.Flush(true);
                }
                // Publish the completed file in the same directory in one operation.
                if (File.Exists(path)) File.Replace(temp, path, null);
                else File.Move(temp, path);
                temp = null;
                return true;
            }
            catch (Exception e) { if (!StorageError(e)) throw; return false; }
            finally
            {
                if (temp != null)
                {
                    try { File.Delete(temp); }
                    catch (Exception e) { if (!StorageError(e)) throw; }
                }
            }
        }
    }
}
