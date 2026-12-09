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

    await youtube.Videos.Streams.DownloadAsync(streamInfo, "C:\\Users\\krzys\\Music\\Spotifaj\\songs\\" + tytul + ".mp3");
}

