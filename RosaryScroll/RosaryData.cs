using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using Windows.UI.Xaml.Media.Imaging;

namespace RosaryScroll
{
    public sealed class MysteryGroup : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        public string Name { get; set; }
        public List<RosaryImage> Images { get; set; }
        public List<RosaryImage> LoopingImages { get; set; }
        private int _activeImageIndex = 1;
        public int ActiveImageIndex
        {
            get { return _activeImageIndex; }
            set
            {
                if (_activeImageIndex != value)
                {
                    _activeImageIndex = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ActiveImageIndex)));
                }
            }
        }
    }

    public sealed class RosaryImage
    {
        public string MysteryName { get; set; }
        public BitmapImage ImageSource { get; set; }
    }

    public static class RosaryData
    {
        public static List<MysteryGroup> CreateMysteries(string setName)
        {
            List<MysteryGroup> mysteries = new List<MysteryGroup>();

            AddMystery(mysteries, setName, "Joyful", "The Annunciation", "joyful-annunciation");
            AddMystery(mysteries, setName, "Joyful", "The Visitation", "joyful-visitation");
            AddMystery(mysteries, setName, "Joyful", "The Nativity", "joyful-nativity");
            AddMystery(mysteries, setName, "Joyful", "The Presentation", "joyful-presentation");
            AddMystery(mysteries, setName, "Joyful", "The Finding in the Temple", "joyful-finding-temple");

            AddMystery(mysteries, setName, "Luminous", "The Baptism in the Jordan", "luminous-baptism");
            AddMystery(mysteries, setName, "Luminous", "The Wedding at Cana", "luminous-cana");
            AddMystery(mysteries, setName, "Luminous", "The Proclamation of the Kingdom", "luminous-proclamation");
            AddMystery(mysteries, setName, "Luminous", "The Transfiguration", "luminous-transfiguration");
            AddMystery(mysteries, setName, "Luminous", "The Institution of the Eucharist", "luminous-eucharist");

            AddMystery(mysteries, setName, "Sorrowful", "The Agony in the Garden", "sorrowful-agony");
            AddMystery(mysteries, setName, "Sorrowful", "The Scourging at the Pillar", "sorrowful-scourging");
            AddMystery(mysteries, setName, "Sorrowful", "The Crowning with Thorns", "sorrowful-crowning");
            AddMystery(mysteries, setName, "Sorrowful", "The Carrying of the Cross", "sorrowful-carrying-cross");
            AddMystery(mysteries, setName, "Sorrowful", "The Crucifixion", "sorrowful-crucifixion");

            AddMystery(mysteries, setName, "Glorious", "The Resurrection", "glorious-resurrection");
            AddMystery(mysteries, setName, "Glorious", "The Ascension", "glorious-ascension");
            AddMystery(mysteries, setName, "Glorious", "The Descent of the Holy Spirit", "glorious-descent");
            AddMystery(mysteries, setName, "Glorious", "The Assumption", "glorious-assumption");
            AddMystery(mysteries, setName, "Glorious", "The Coronation", "glorious-coronation");

            return mysteries;
        }

        private static void AddMystery(List<MysteryGroup> mysteries, string requestedSetName, string setName, string name, string filePrefix)
        {
            if (setName != requestedSetName)
            {
                return;
            }

            MysteryGroup mystery = new MysteryGroup
            {
                Name = name,
                Images = new List<RosaryImage>(),
                LoopingImages = new List<RosaryImage>()
            };

            string installPath = Windows.ApplicationModel.Package.Current.InstalledLocation.Path;
            string mysteriesFolder = Path.Combine(installPath, "Assets", "Mysteries");
            if (!Directory.Exists(mysteriesFolder))
            {
                mysteriesFolder = Path.Combine(installPath, "RosaryScroll", "Assets", "Mysteries");
            }

            for (int imageNumber = 1; imageNumber <= 30; imageNumber++)
            {
                string filename = filePrefix + "-" + imageNumber.ToString("00") + ".jpg";
                string fullPath = Path.Combine(mysteriesFolder, filename);
                if (File.Exists(fullPath))
                {
                    string imageUri = "ms-appx:///Assets/Mysteries/" + filename;
                    mystery.Images.Add(new RosaryImage
                    {
                        MysteryName = name,
                        ImageSource = new BitmapImage(new Uri(imageUri))
                    });
                }
            }

            if (mystery.Images.Count == 0)
            {
                string fallbackUri = "ms-appx:///Assets/Mysteries/" + filePrefix + "-01.jpg";
                mystery.Images.Add(new RosaryImage
                {
                    MysteryName = name,
                    ImageSource = new BitmapImage(new Uri(fallbackUri))
                });
            }

            mystery.LoopingImages.Add(mystery.Images[mystery.Images.Count - 1]);
            mystery.LoopingImages.AddRange(mystery.Images);
            mystery.LoopingImages.Add(mystery.Images[0]);

            mysteries.Add(mystery);
        }
    }
}
