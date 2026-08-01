using PlaylistApp.Models.Entities;
namespace PlaylistApp.Data
{
    public static class MockDatabase
    {
        public static List<Playlist> Playlists { get; set; } = new List<Playlist>
        {
            new Playlist
            {
                Title = "Chill OPM Acoustic Jam",
                CreatorName = "System",
                Videos = new List<VideoItem>
                {
                    new VideoItem { YouTubeUrl = "[https://www.youtube.com/watch?v=3MFMBC2P8Oc&list=RD3MFMBC2P8Oc&start_radio=1](https://www.youtube.com/watch?v=3MFMBC2P8Oc&list=RD3MFMBC2P8Oc&start_radio=1)...", TrackNote = "\r\nSilent Sanctuary - 14 (Official Lyric Video)" },
                        new VideoItem { YouTubeUrl = "[https://www.youtube.com/watch?v=oh_bHCQcPOw&list=RDoh_bHCQcPOw&start_radio=1](https://www.youtube.com/watch?v=oh_bHCQcPOw&list=RDoh_bHCQcPOw&start_radio=1)...", TrackNote = "\r\nSilent Sanctuary - Kundiman (Lyrics)" }
                        }
                    }
                };
            }
        }