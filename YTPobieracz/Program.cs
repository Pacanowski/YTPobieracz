using YoutubeExplode;
using YoutubeExplode.Videos.Streams;

var youtube = new YoutubeClient();

while (true)
{
    Console.WriteLine("Daj link do filmy z yt:");
    string url = Console.ReadLine();

    var stream = await youtube.Videos.Streams.GetManifestAsync(url);
    var streamInfo = stream.GetAudioOnlyStreams().GetWithHighestBitrate();

    var vid = await youtube.Videos.GetAsync(url);
    string tytul = vid.Title;
    string autor = vid.Author.ChannelTitle;

    int k = 0;

    if(tytul.Length > autor.Length)
    {
        for (int i = 0; i <= autor.Length - 1; i++)
        {
            if (autor[i] == tytul[i]) k++;
        }
    }
  
    
    if(autor.EndsWith(" - Topic"))
    {
        autor = autor.Substring(0, autor.Length - 8);
    }

    if (k == autor.Length){
        await youtube.Videos.Streams.DownloadAsync(streamInfo, "C:\\Users\\krzys\\Music\\Spotifaj\\songs\\" + tytul + ".mp3");
    }
    else
    {
        await youtube.Videos.Streams.DownloadAsync(streamInfo, "C:\\Users\\krzys\\Music\\Spotifaj\\songs\\" + autor + " - " + tytul + ".mp3");
    }

    
}

