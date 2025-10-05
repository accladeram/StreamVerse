using CleanArchitecture.Data;
using CleanArchitecture.Domain;
using Microsoft.EntityFrameworkCore;

StreamerDbContext dbContext = new();

//QueryStreaming();
//await QueryFilter();
//Console.WriteLine("Press any key to exit");
//Console.ReadKey();
//QueryMethods();
//await QueryLinq();
//await TrackingAndNotTracking();
//await AddNewStreamerWithVideo();
//await AddNewStreamerWithVideoId();
//await AddNewActorWithVideo();
//await AddNewDirectorWithVideo();
await MultipleEntitiesQuey();


void QueryStreaming() { 
    var streamers = dbContext!.Streamers!.ToList();
    foreach (var streamer in streamers) { 
        Console.WriteLine($"Streamer: {streamer.Name}");
    }
}

async Task QueryFilter()
{ 
    Console.WriteLine($"Insert a streaming name to filter");
    var streamingName= Console.ReadLine();
    var streamers= await dbContext.Streamers.Where(x=>x.Name.Equals(streamingName)).ToListAsync();
    foreach (var streamer in streamers)
    {
        Console.WriteLine($"{streamer.Id} - {streamer.Name}");
    }
    var streamerPartialResults= await dbContext.Streamers
        .Where(x => x.Name!.Contains(streamingName!))
        .ToListAsync();

    var streamerPartialResults2 = await dbContext.Streamers
        .Where(x => EF.Functions.Like(x.Name,$"%{streamingName}%"))
        .ToListAsync();


    foreach (var streamer in streamerPartialResults2)
    {
        Console.WriteLine($"{streamer.Id} - {streamer.Name}");
    }

}

async Task QueryMethods() {
    var streamer = dbContext!.Streamers!;
    //devuelve el primer elemento que encuentra o error si no encuentra ninguno
    var firstAsync = await streamer.Where(y => y.Name.Contains("a")).FirstAsync();
    //devuelve el primer elemento que encuentra o null si no encuentra ninguno
    var firstOrDefaultAsync = await streamer.Where(y => y.Name.Contains("a")).FirstOrDefaultAsync();
    //tiene la misma funcionalidad que el anterior pero mas simplificado, se puede usar directamente el filtro en el metodo
    var firstOrDefaultAsync_v2 =await streamer.FirstOrDefaultAsync(y => y.Name.Contains("a"));
    // devuelve solo 1 elemento, si tienen mas de 1 o ninguno lanza error
    var singleAsync = await streamer.Where(y => y.Id == 1).SingleAsync();
    // devuelve solo 1 elemento o null si no encuentra ninguno
    var singleOrDefaultAsync = await streamer.Where(y => y.Id == 1).SingleOrDefaultAsync();
    //busqueda por la llave primaria, si no encuentra nada devuelve null
    var findAsync = await streamer.FindAsync(1);
}

async Task QueryLinq() {
    Console.WriteLine("Write the streamer name ");
    var streamerName=Console.ReadLine();
    var streamers = await (from i in dbContext.Streamers
                           where EF.Functions.Like(i.Name, $"%{streamerName}%")
                           select i).ToListAsync();
    foreach (var streamer in streamers)
    {
        Console.WriteLine($"{streamer.Id} - {streamer.Name}");
    }
}


async Task AddNewRecords() {
    Streamer streamer = new()
    {
        Name = "Disney",
        Url = "https://www.disney.com"
    };
    dbContext!.Streamers.Add(streamer);
    await dbContext.SaveChangesAsync();
    var movies = new List<Video>()
{
    new Video()
    {
        Title="Up",
        StreamerId=streamer.Id
    },
    new Video()
    {
        Title="StarWars",
        StreamerId=streamer.Id
    },
    new Video()
    {
        Title="Cenicienta",
        StreamerId=streamer.Id
    },
    new Video()
    {
        Title="Sirenita",
        StreamerId=streamer.Id
    }
};

    await dbContext.AddRangeAsync(movies);
    await dbContext.SaveChangesAsync();

}

async Task TrackingAndNotTracking() { 

    var streamerWithTracking= await dbContext!.Streamers!.FirstOrDefaultAsync(x=>x.Id==1);
    // usamos cuando no necesitamos actualizar/eliminar el registro,ya que no se hace un seguimiento del objeto
    var streamerWithNotTracking = await dbContext!.Streamers!.AsNoTracking().FirstOrDefaultAsync(x => x.Id == 2);

    streamerWithTracking.Name="Netflix - Super";
    streamerWithNotTracking!.Name = "HBO - Super";
    await dbContext!.SaveChangesAsync();

}


async Task AddNewStreamerWithVideo() { 
 var pantaya= new Streamer()
    {
        Name="Pantaya",
        Url="https://www.pantaya.com"
    };
    var video1 = new Video()
    {
        Title="Hunger Games",
        Streamer=pantaya
    };

    await dbContext!.AddAsync(video1);
    await dbContext.SaveChangesAsync();
}

async Task AddNewStreamerWithVideoId() {
    var batmanForever = new Video
    {
        Title = "Batman Forever",
        StreamerId = 2
    };
    await dbContext!.AddAsync(batmanForever);
    await dbContext.SaveChangesAsync();
}

async Task AddNewActorWithVideo() {

    var actor = new Actor
    {
        Name = "Leonardo",
        Surname = "Dicaprio"
    };

    await dbContext!.AddAsync(actor);
    await dbContext.SaveChangesAsync();

    var videoActor = new VideoActor
    {
        ActorId = actor.Id,
        VideoId = 3
    };
    await dbContext!.AddAsync(videoActor);
    await dbContext.SaveChangesAsync();

}


async Task AddNewDirectorWithVideo()
{ 
    var director= new Director
    {
        Name = "Steven",
        Lastname = "Spielberg",
        videoId = 4
    };
    await dbContext!.AddAsync(director);
    await dbContext!.SaveChangesAsync();

}


async Task MultipleEntitiesQuey() {
    //var videoWithActors = await dbContext!.Videos!
    //                                      .Include(q=>q.Actors)
    //                                      .FirstOrDefaultAsync(q=>q.Id==1);
    //var actor = await dbContext!.Actors!.Select(q=>q.Name).ToListAsync();


    var videoWithDirector =await dbContext!.Videos!
                                          .Where(q=>q.Director != null)
                                          .Include(q => q.Director)
                                          .Select( q=>
                                            new {
                                                Director_Mio=$"{q.Director!.Name} {q.Director!.Lastname}",
                                                Movie= q.Title
                                            }
                                           )
                                          .ToListAsync();
    foreach (var pelicula in videoWithDirector)
    {
        Console.WriteLine($"{pelicula.Movie} - {pelicula.Director_Mio}");

    }
}
