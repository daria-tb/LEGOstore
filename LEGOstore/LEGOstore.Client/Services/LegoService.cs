using LEGOstore.Client.Models;

namespace LEGOstore.Client.Services;

public class LegoService
{
    private readonly List<LegoSet> _products = new()
    {
        new LegoSet { Id = 1, Name = "LEGO Creator Ferrari", Price = 1200, Theme = "Creator", Pieces = 250, ImageUrl = "https://www.obchodvpraze.cz/fotky31539/fotos/_vyr_85118718d6cfd689db0da119dce0568eae586.jpg" },
        new LegoSet { Id = 2, Name = "LEGO Star Wars Stormtrooper", Price = 2800, Theme = "Star Wars", Pieces = 647, ImageUrl = "https://img-cdn.heureka.group/v1/553fb9bf-fc18-546d-9736-549f7de4fa86.jpg" },
        new LegoSet { Id = 3, Name = "LEGO City Police Car", Price = 3500, Theme = "City", Pieces = 94, ImageUrl = "https://img-cdn.heureka.group/v1/42b2a919-fc1f-483b-a289-60cddfde4fa2.jpg" },
        new LegoSet { Id = 4, Name = "LEGO Technic McLaren", Price = 4000, Theme = "Technic", Pieces = 830, ImageUrl = "https://www.morekostek.cz/img/p/2/0/5/7/7/20577-thickbox_default.jpg" },
        new LegoSet { Id = 5, Name = "LEGO Technic Crane", Price = 5500, Theme = "Technic", Pieces = 1200, ImageUrl = "https://www.obchodvpraze.cz/fotky31539/fotos/_vyr_55046d5dbbd258152db8aad66f1c9fb200117.jpg" },
        new LegoSet { Id = 6, Name = "LEGO Harry Potter Castle", Price = 8000, Theme = "Harry Potter", Pieces = 2000, ImageUrl = "https://img-cdn.heureka.group/v1/c903ccaf-e6f8-4f3c-b91c-c8cc68866797.jpg" },
        new LegoSet { Id = 7, Name = "LEGO Ninjago Dragon", Price = 2200, Theme = "Ninjago", Pieces = 500, ImageUrl = "https://img-cdn.heureka.group/v1/b933e262-d6ac-4a87-bb7c-a12eafc24f2a.jpg" },
        new LegoSet { Id = 8, Name = "LEGO Friends House", Price = 3100, Theme = "Friends", Pieces = 700, ImageUrl = "https://img-cdn.heureka.group/v1/1837e1a7-bebc-44d7-89ba-bd5e7c0c9014.jpg" },
        new LegoSet { Id = 9, Name = "LEGO Space Shuttle", Price = 4500, Theme = "Creator", Pieces = 1100, ImageUrl = "https://data.pompo.cz/data/tmp/3/2/154962_3.jpg?1675940852_1" },
        new LegoSet { Id = 10, Name = "LEGO Speed Champions Porsche", Price = 1800, Theme = "Speed Champions", Pieces = 300, ImageUrl = "https://d25-a.sdn.cz/d_25/c_img_gW_B9/m8Tcjw.jpeg" },
        new LegoSet { Id = 11, Name = "LEGO Marvel Iron Man Lab", Price = 2500, Theme = "Marvel", Pieces = 400, ImageUrl = "https://encrypted-tbn3.gstatic.com/shopping?q=tbn:ANd9GcTNIsllWsh6SxQ1Af3ZEj6ZcujpBSRvEBX4US4OUislhgm0cikaJOkal_1q8XuTeKZ2QPb7Oxk" },
        new LegoSet { Id = 12, Name = "LEGO Minecraft Creeper Mine", Price = 3200, Theme = "Minecraft", Pieces = 600, ImageUrl = "https://d25-a.sdn.cz/d_25/c_img_G_Hv/ZiRh0n.jpeg" },
        new LegoSet { Id = 13, Name = "LEGO Classic Creative Box", Price = 900, Theme = "Classic", Pieces = 450, ImageUrl = "https://img-cdn.heureka.group/v1/06e60568-41fb-56d1-8151-f7cbb329be99.jpg" },
        new LegoSet { Id = 14, Name = "LEGO Architecture London", Price = 2000, Theme = "Architecture", Pieces = 460, ImageUrl = "https://img-cdn.heureka.group/v1/237f053c-9862-57c1-bc5b-82dfc368c526.jpg" },
        new LegoSet { Id = 15, Name = "LEGO Duplo Train", Price = 1500, Theme = "Duplo", Pieces = 50, ImageUrl = "https://img-cdn.heureka.group/v1/58ae4bc2-ad75-42f8-b4d7-9f3af12791ed.jpg" },
        new LegoSet { Id = 16, Name = "LEGO Boost Robot", Price = 4800, Theme = "Boost", Pieces = 840, ImageUrl = "https://d25-a.sdn.cz/d_25/c_img_E_DS/iUJBqdc.jpeg" },
        new LegoSet { Id = 17, Name = "LEGO Ideas Ship in a Bottle", Price = 3000, Theme = "Ideas", Pieces = 960, ImageUrl = "https://m.media-amazon.com/images/I/91sJjyKNhbL.jpg" },
        new LegoSet { Id = 18, Name = "LEGO Hidden Side Ghost Train", Price = 2700, Theme = "Hidden Side", Pieces = 690, ImageUrl = "https://m.media-amazon.com/images/I/81T13lGpEwL._AC_UF350,350_QL50_.jpg" },
        new LegoSet { Id = 19, Name = "LEGO City Fire Station", Price = 3800, Theme = "City", Pieces = 500, ImageUrl = "https://m.media-amazon.com/images/I/81ZGqsNWyPL.jpg" },
        new LegoSet { Id = 20, Name = "LEGO Star Wars Millennium Falcon", Price = 9500, Theme = "Star Wars", Pieces = 1300, ImageUrl = "https://img-cdn.heureka.group/v1/cc70bc68-6c8a-517b-90e7-d711ca129320.jpg" }
    };

    public List<LegoSet> GetProducts() => _products;
}