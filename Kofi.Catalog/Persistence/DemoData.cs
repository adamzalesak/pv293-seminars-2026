using Kofi.Catalog.Models;

namespace Kofi.Catalog.Persistence;

internal static class DemoData
{
    public static void Seed(CatalogDbContext db)
    {
        if (db.Products.Any())
        {
            return;
        }

        db.Products.AddRange(
            P(Guid.Parse("3f2a8c61-5d4e-4b7a-9e1c-0a6b2d8f4e11"), "Etiopie Yirgacheffe 250 g",
                "Zrnková, světlé pražení, praná metoda, tóny citrusů", 12.50m, status: ProductStatus.Active,
                roastedOn: Roasted(6), origin: "Etiopie", imageUrl: "/images/products/etiopie-yirgacheffe.jpg"),
            P(Guid.Parse("7c1e9b42-0f3d-4a6e-8b25-d4f1a9c3e522"), "Kolumbie Huila 250 g",
                "Zrnková, střední pražení, čokoláda a oříšky", 10.90m, status: ProductStatus.Active,
                roastedOn: Roasted(9), origin: "Kolumbie", imageUrl: "/images/products/kolumbie-huila.jpg"),
            P(Guid.Parse("d3a7e2c5-8b14-4f69-a0d2-6c5e1b9f4a71"), "Výběr pražírny — ovocná 250 g",
                "Zrnková, každé balení jiná káva s ovocnými tóny podle výběru pražírny", 11.90m,
                status: ProductStatus.Active, roastedOn: Roasted(5)),
            P(Guid.Parse("6e0b9f37-c2a8-4d15-b7e4-0f3a8d6c2e92"), "Výběr pražírny — čokoládová 250 g",
                "Zrnková, každé balení jiná káva s tóny čokolády a oříšků podle výběru pražírny", 10.90m,
                status: ProductStatus.Active, roastedOn: Roasted(5)),
            P(Guid.Parse("b5d84e17-2a9c-4f3b-a6e0-91c7f2d5b833"), "Brazílie Santos 1 kg",
                "Zrnková do espressa, tmavší pražení", 27.90m, status: ProductStatus.Active, roastedOn: Roasted(4),
                origin: "Brazílie", imageUrl: "/images/products/brazilie-santos.jpg"),
            P(Guid.Parse("e9a6c3d0-7b1f-4e85-9d42-3f0b8a6c1d44"), "Etiopie Yirgacheffe mletá 250 g",
                "Mletá na filtr, hrubost pro V60", 12.90m, status: ProductStatus.Active, roastedOn: Roasted(13),
                origin: "Etiopie", imageUrl: "/images/products/etiopie-mleta.jpg"),
            P(Guid.Parse("1d7f0a95-c4e2-4b68-8a3d-6e9c2f1b7a55"), "Kapsle Espresso Forte 10 ks",
                "Kompatibilní s Nespresso, intenzita 9", 4.90m, status: ProductStatus.Active,
                roastedOn: Roasted(21), imageUrl: "/images/products/kapsle-espresso.jpg"),
            P(Guid.Parse("5a3e8d26-9f1b-4c7e-b0a4-2d6f8e1c9b66"), "Kapsle Lungo Delicato 10 ks",
                "Kompatibilní s Nespresso, intenzita 5", 4.90m, status: ProductStatus.Active,
                roastedOn: Roasted(27), imageUrl: "/images/products/kapsle-lungo.jpg"),
            P(Guid.Parse("8e2b5f19-3c7a-4d0e-91b6-a4f2c8e5d077"), "Ruční mlýnek Kompakt",
                "Kuželové ocelové kameny, 24 stupňů hrubosti", 89.00m, status: ProductStatus.Active,
                imageUrl: "/images/products/mlynek.jpg"),
            P(Guid.Parse("6b0e3f84-2d7a-4c19-9e56-b1a8d4c7f2e0"), "Papírové filtry V60 02, 100 ks", "Jednorázové filtry",
                6.90m, status: ProductStatus.Active, imageUrl: "/images/products/filtry-v60.jpg"),
            P(Guid.Parse("2c9d4a70-e6b3-4f81-8d5c-7b1e3a9f6088"), "Překapávač V60 02",
                "Keramický, včetně 10 papírových filtrů", 24.90m, status: ProductStatus.Active,
                imageUrl: "/images/products/v60.jpg"),
            P(Guid.Parse("f4b1c7e8-5a2d-4e93-b7f0-c3e9d6a2b199"), "Konvice s husím krkem 1 l", "Na sporák, matná černá",
                44.90m, status: ProductStatus.Active, imageUrl: "/images/products/konvice.jpg"),
            P(Guid.Parse("9b6e2d53-1f8c-4a07-a5e3-8d4b0c7f2e1a"), "Sypaný čaj Darjeeling 100 g", "První sklizeň",
                8.50m, status: ProductStatus.Active, origin: "Indie", imageUrl: "/images/products/darjeeling.jpg"),
            P(Guid.Parse("c8f3a1b4-6d9e-4c25-8e71-5b2a0f9d3c2b"), "Cupping lžíce", "Ukončená řada",
                9.90m, status: ProductStatus.Inactive),
            P(Guid.Parse("3ac41d59-d8a3-4183-8603-89d056e80530"), "Keňa Nyeri AA 250 g",
                "Zrnková, světlé pražení, černý rybíz a grapefruit", 14.20m, status: ProductStatus.Active,
                roastedOn: Roasted(7), origin: "Keňa"),
            P(Guid.Parse("9c588730-07eb-44c7-a890-849ff7a87e20"), "Guatemala Antigua 250 g",
                "Zrnková, střední pražení, kakao a karamel", 11.50m, status: ProductStatus.Active,
                roastedOn: Roasted(8), origin: "Guatemala"),
            P(Guid.Parse("9c955e03-5a9b-4c47-8d5f-0207e5b79aa9"), "Etiopie Sidamo 1 kg",
                "Zrnková, světlé pražení, borůvky a jasmín", 39.90m, status: ProductStatus.Active,
                roastedOn: Roasted(10), origin: "Etiopie"),
            P(Guid.Parse("cf107d59-9aac-4016-a92d-090fbf276263"), "Kolumbie bez kofeinu 250 g",
                "Zrnková, střední pražení, kofein odstraněn vodou", 11.90m, status: ProductStatus.Active,
                roastedOn: Roasted(12), origin: "Kolumbie"),

            // The rest of the range a few months in: more origins, blends,
            // capsules, teas and kit, some of it sold out or on its way.
            P(Guid.Parse("8df29bf0-07e5-51a2-b139-71ba02004d9e"), "Etiopie Guji Hambela 250 g", "Zrnková, světlé pražení, přírodní metoda, jahody a bergamot", 14.90m, status: ProductStatus.Active, roastedOn: Roasted(6), origin: "Etiopie"),
            P(Guid.Parse("8b80d540-c4f3-5761-b6c4-e5ae1fe599be"), "Etiopie Limu 250 g", "Zrnková, střední pražení, praná metoda, broskev a čaj", 12.90m, status: ProductStatus.Active, roastedOn: Roasted(11), origin: "Etiopie"),
            P(Guid.Parse("9b8ee2ec-f7a9-57aa-b6bb-f19bb56a4706"), "Etiopie bez kofeinu 250 g", "Zrnková, střední pražení, kofein odstraněn vodou, meruňka a med", 12.90m, status: ProductStatus.Active, roastedOn: Roasted(15), origin: "Etiopie"),
            P(Guid.Parse("35beba77-2f5b-58f2-af55-2bd619e9deca"), "Keňa Kirinyaga AA 250 g", "Zrnková, světlé pražení, rybíz, rebarbora a třtinový cukr", 15.50m, status: ProductStatus.Active, roastedOn: Roasted(5), origin: "Keňa"),
            P(Guid.Parse("014c1dc9-aecf-5206-a77d-b2efaba1ce6f"), "Keňa Embu Peaberry 250 g", "Zrnková, světlé pražení, hrášková zrna, grapefruit a rajče", 14.90m, status: ProductStatus.Active, roastedOn: Roasted(9), origin: "Keňa"),
            P(Guid.Parse("0203c697-b907-5c79-870c-dfa83d9437c1"), "Kolumbie Nariño 250 g", "Zrnková, světlé pražení, červené jablko a panela", 12.50m, status: ProductStatus.Active, roastedOn: Roasted(7), origin: "Kolumbie"),
            P(Guid.Parse("795eb711-fb23-519d-9eb3-42da5a609860"), "Kolumbie Tolima 1 kg", "Zrnková do espressa, střední pražení, mléčná čokoláda", 34.90m, status: ProductStatus.Active, roastedOn: Roasted(10), origin: "Kolumbie"),
            P(Guid.Parse("36488ed6-2759-503e-a327-8bf489886187"), "Brazílie Cerrado 250 g", "Zrnková, střední pražení, lískový ořech a karamel", 9.90m, status: ProductStatus.Active, roastedOn: Roasted(8), origin: "Brazílie"),
            P(Guid.Parse("631057a6-be21-59c2-9cfd-843376b007c9"), "Brazílie Mogiana mletá 250 g", "Mletá na moka konvičku, tmavší pražení, hořká čokoláda", 9.50m, status: ProductStatus.Active, roastedOn: Roasted(14), origin: "Brazílie"),
            P(Guid.Parse("ed0baea4-81b6-51f4-bca6-0d4228d8b7d0"), "Guatemala Huehuetenango 250 g", "Zrnková, střední pražení, švestka a kakao", 12.90m, status: ProductStatus.Active, roastedOn: Roasted(6), origin: "Guatemala"),
            P(Guid.Parse("049f4a8f-cf07-5c7a-aec6-50d7855d6b92"), "Kostarika Tarrazú 250 g", "Zrnková, střední pražení, praná metoda, pomeranč a mléčná čokoláda", 13.50m, status: ProductStatus.Active, roastedOn: Roasted(9), origin: "Kostarika"),
            P(Guid.Parse("a0093035-ba2a-5d3e-9a11-804ad636a39b"), "Kostarika West Valley Honey 250 g", "Zrnková, světlé pražení, honey metoda, meruňka a med", 14.50m, status: ProductStatus.Active, roastedOn: Roasted(4), origin: "Kostarika"),
            P(Guid.Parse("3a1dbd86-ad7a-5a31-9b35-2670546dd609"), "Kostarika Las Lajas 250 g", "Zrnková, světlé pražení, black honey, třešeň a rum; připravujeme", 15.90m, status: ProductStatus.Draft, origin: "Kostarika"),
            P(Guid.Parse("624de3b3-d666-5cbf-94fa-bc659716cf83"), "Honduras Marcala 250 g", "Zrnková, střední pražení, bio, karamel a pekanové ořechy", 11.50m, status: ProductStatus.Active, roastedOn: Roasted(12), origin: "Honduras"),
            P(Guid.Parse("0bf28144-0602-5f97-8ca6-3867317aa051"), "Salvador Santa Ana Pacamara 250 g", "Zrnková, světlé pražení, velká zrna Pacamara, grep a tmavý cukr", 15.90m, status: ProductStatus.Active, roastedOn: Roasted(8), origin: "Salvador"),
            P(Guid.Parse("642a86d8-244e-53ac-bfa1-d2b1e9f762af"), "Nikaragua Jinotega 250 g", "Zrnková, střední pražení, mandle a sušené švestky", 11.90m, status: ProductStatus.Active, roastedOn: Roasted(10), origin: "Nikaragua"),
            P(Guid.Parse("40951f6e-2e3a-5c5c-90d0-5ac336ff3479"), "Panama Boquete Geisha 100 g", "Zrnková, světlé pražení, jasmín, bergamot a broskev; malá sklizeň", 29.90m, status: ProductStatus.Active, roastedOn: Roasted(5), origin: "Panama"),
            P(Guid.Parse("78c59dae-cd2b-5608-8b10-c527dbf4b4cb"), "Mexiko Chiapas 250 g", "Zrnková, střední pražení, bio, kakao a vlašský ořech", 11.50m, status: ProductStatus.Active, roastedOn: Roasted(13), origin: "Mexiko"),
            P(Guid.Parse("25e6c51c-827f-5fee-83cd-26b83650654a"), "Peru Cajamarca 250 g", "Zrnková, střední pražení, bio a fairtrade, mléčná čokoláda a mandarinka", 11.90m, status: ProductStatus.Active, roastedOn: Roasted(9), origin: "Peru"),
            P(Guid.Parse("c05c5002-ea80-59d7-9832-97591ad5b89e"), "Rwanda Nyamasheke 250 g", "Zrnková, světlé pražení, červený rybíz a černý čaj", 13.90m, status: ProductStatus.Active, roastedOn: Roasted(7), origin: "Rwanda"),
            P(Guid.Parse("bc9ae600-ea35-5502-9e30-8ffa28e400af"), "Burundi Kayanza 250 g", "Zrnková, světlé pražení, ibišek a brusinka", 13.90m, status: ProductStatus.Active, roastedOn: Roasted(11), origin: "Burundi"),
            P(Guid.Parse("231278ce-269c-53e6-96b5-c237f90c4623"), "Tanzanie Kilimanjaro Peaberry 250 g", "Zrnková, střední pražení, hrášková zrna, černý čaj a citron", 13.50m, status: ProductStatus.Active, roastedOn: Roasted(16), origin: "Tanzanie"),
            P(Guid.Parse("20967da6-21f6-5d0e-bee0-b793f53629a4"), "Uganda Rwenzori 250 g", "Zrnková, střední pražení, přírodní metoda, datle a kakao", 11.90m, status: ProductStatus.Active, roastedOn: Roasted(12), origin: "Uganda"),
            P(Guid.Parse("f3665af0-748d-56fb-9e40-9cfcee03a432"), "Indonésie Sumatra Mandheling 250 g", "Zrnková, tmavší pražení, zemitá, cedr a hořká čokoláda", 12.50m, status: ProductStatus.Active, roastedOn: Roasted(10), origin: "Indonésie"),
            P(Guid.Parse("d9f382df-79a5-5833-98e8-cbf58eca8695"), "Indonésie Java Ijen 250 g", "Zrnková, střední pražení, koření a třtinový cukr", 12.90m, status: ProductStatus.Active, roastedOn: Roasted(14), origin: "Indonésie"),
            P(Guid.Parse("e0bb6c88-349b-5d6c-8e94-ac155028cd8e"), "Indie Monsoon Malabar 250 g", "Zrnková, tmavší pražení, monzunová úprava, kořeněná a plná", 11.50m, status: ProductStatus.Active, roastedOn: Roasted(18), origin: "Indie"),
            P(Guid.Parse("07dc8169-ac66-5722-97cb-558ea55c81fb"), "Vietnam Robusta Dak Lak 1 kg", "Zrnková robusta do espressa, tmavé pražení, hodně kofeinu", 19.90m, status: ProductStatus.Active, roastedOn: Roasted(9), origin: "Vietnam"),
            P(Guid.Parse("b80dc227-0652-5d85-9c42-93cec0d923ea"), "Jemen Haraaz 100 g", "Zrnková, světlé pražení, přírodní metoda, sušené ovoce a koření", 24.90m, status: ProductStatus.Active, roastedOn: Roasted(12), origin: "Jemen"),
            P(Guid.Parse("8a53b820-c825-540a-8044-981160f2d1d2"), "Espresso směs Milano 1 kg", "Zrnková směs Brazílie a Indie, tmavší pražení, do mléčných nápojů", 26.90m, status: ProductStatus.Active, roastedOn: Roasted(6)),
            P(Guid.Parse("2a4da38a-75d2-5f0d-97bb-281879a12ded"), "Espresso směs Crema 250 g", "Zrnková směs s 20 % robusty, hustá crema", 9.90m, status: ProductStatus.Active, roastedOn: Roasted(7)),
            P(Guid.Parse("684f5661-568d-500e-8c05-f23e64cd93bb"), "Směs na filtr Ranní 250 g", "Zrnková směs Etiopie a Kolumbie, světlé pražení", 10.90m, status: ProductStatus.Active, roastedOn: Roasted(8)),
            P(Guid.Parse("fda426bf-0744-5ae0-bccb-f2823c1a205e"), "Espresso směs Milano mletá 250 g", "Mletá na espresso, tmavší pražení", 8.90m, status: ProductStatus.Active, roastedOn: Roasted(20)),
            P(Guid.Parse("7326e10f-e8e3-5835-9a16-d2026ba014f7"), "Kapsle Ristretto 10 ks", "Kompatibilní s Nespresso, intenzita 11", 4.90m, status: ProductStatus.Active, roastedOn: Roasted(25)),
            P(Guid.Parse("08cd70c4-f472-5ec2-a7ea-723479c46568"), "Kapsle Bez kofeinu 10 ks", "Kompatibilní s Nespresso, intenzita 6", 4.90m, status: ProductStatus.Active, roastedOn: Roasted(30)),
            P(Guid.Parse("2af26cc2-6adf-5392-a023-445c1df21c33"), "Kapsle Etiopie 10 ks", "Kompatibilní s Nespresso, jednodruhová, intenzita 4", 5.50m, status: ProductStatus.Active, roastedOn: Roasted(22), origin: "Etiopie"),
            P(Guid.Parse("60077c6e-9811-5c57-99ae-b28b6d4635a1"), "Kapsle Espresso Forte 50 ks", "Kompatibilní s Nespresso, intenzita 9, výhodné balení", 21.90m, status: ProductStatus.Active, roastedOn: Roasted(21)),
            P(Guid.Parse("cc860bf7-12df-594e-ac3c-ff23eb4d303d"), "Kapsle Vanilka 10 ks", "Kompatibilní s Nespresso, aromatizovaná; doprodej", 4.50m, status: ProductStatus.Discontinued, roastedOn: Roasted(40)),
            P(Guid.Parse("01e2117a-0c2d-5483-9a90-45d0dc0665a1"), "Zelený čaj Sencha 100 g", "Japonský zelený čaj, svěží a travnatý", 9.90m, status: ProductStatus.Active, origin: "Japonsko"),
            P(Guid.Parse("fa22a1ef-ea20-518f-910a-100d56272cdb"), "Matcha 30 g", "Japonský práškový čaj, ceremoniální kvalita", 16.90m, status: ProductStatus.Active, origin: "Japonsko"),
            P(Guid.Parse("682ed162-f883-519c-9566-9a7fac8a1c12"), "Earl Grey 100 g", "Černý čaj Ceylon s bergamotem", 7.50m, status: ProductStatus.Active, origin: "Srí Lanka"),
            P(Guid.Parse("b562e756-f384-5ca6-88b3-7e246cd7339b"), "Rooibos 100 g", "Bylinný, bez kofeinu, vanilka a med", 6.90m, status: ProductStatus.Active, origin: "Jihoafrická republika"),
            P(Guid.Parse("0fa89965-b053-5281-b3fc-00a940991592"), "AeroPress Original", "Ruční lis na kávu, včetně 350 filtrů", 39.90m, status: ProductStatus.Active),
            P(Guid.Parse("88f4ce15-44fd-57ec-9e91-fb239a61c647"), "French press 1 l", "Sklo a nerez, na 8 šálků", 29.90m, status: ProductStatus.Active),
            P(Guid.Parse("db1a287c-51a9-5121-b98c-49b0f216e7fd"), "Moka konvička na 3 šálky", "Hliník, na plyn a elektrický sporák", 24.90m, status: ProductStatus.Active),
            P(Guid.Parse("a8fe799d-7202-5ec0-affd-301c6c8e15bc"), "Chemex na 6 šálků", "Skleněný překapávač s dřevěným límcem", 49.90m, status: ProductStatus.Active),
            P(Guid.Parse("d3ffce77-31d3-5dce-8337-83a6df73547b"), "Filtry Chemex, 100 ks", "Čtvercové papírové filtry, bělené", 11.90m, status: ProductStatus.Active),
            P(Guid.Parse("ce4b5cff-1608-5c0f-80ed-d1468e35c5ec"), "Kalita Wave 185", "Nerezový překapávač s plochým dnem", 34.90m, status: ProductStatus.Active),
            P(Guid.Parse("ecd53f98-0024-5643-b478-82fcaf3e609b"), "Filtry Kalita Wave 185, 50 ks", "Vlnité papírové filtry", 7.90m, status: ProductStatus.Active),
            P(Guid.Parse("fe556d18-6be4-5b1c-a0ce-514d090cf036"), "Digitální váha s časovačem", "Přesnost 0,1 g, do 2 kg, nabíjení přes USB-C", 34.90m, status: ProductStatus.Active),
            P(Guid.Parse("33bb547d-07de-5371-95e4-3356cfc5b018"), "Elektrický mlýnek Burr Pro", "Kuželové kameny, 40 stupňů hrubosti, od espressa po french press", 189.00m, status: ProductStatus.Active),
            P(Guid.Parse("4c6649ed-9c8e-5f86-8ad8-8588ef04c3dd"), "Elektrická konvice s regulací teploty", "Husí krk, 0,9 l, teplota na stupeň", 79.90m, status: ProductStatus.Active),
            P(Guid.Parse("7b92180d-5be9-571a-99a8-c2ab051f4fe0"), "Cold brew láhev 1 l", "Sklo s nerezovým sítkem, na studené louhování", 22.90m, status: ProductStatus.Active),
            P(Guid.Parse("093ff171-3ab2-5fc3-b31a-46af18d0c8ab"), "Mléčná konvička 350 ml", "Nerez, na šlehání mléka", 16.90m, status: ProductStatus.Active),
            P(Guid.Parse("c8bc66ea-f811-50cd-a755-83e04b73d70d"), "Tamper 58 mm", "Nerezový, dřevěná rukojeť", 27.90m, status: ProductStatus.Active),
            P(Guid.Parse("03112595-a03d-5b75-953b-b84226c02b38"), "Termohrnek 350 ml", "Dvojitá stěna, těsné víčko", 19.90m, status: ProductStatus.Active),
            P(Guid.Parse("609bed3c-29b4-59f0-926d-da60624542be"), "Keramický hrnek 300 ml", "Ručně glazovaný, myčka ano", 12.90m, status: ProductStatus.Active),
            P(Guid.Parse("af95140c-9b3f-57e9-b4d5-7916da77057d"), "Čisticí tablety do kávovaru, 100 ks", "Na páky a automaty", 14.90m, status: ProductStatus.Active),
            P(Guid.Parse("d9bde600-74f0-51ca-82d8-4372a8d786d4"), "Odvápňovač 500 ml", "Tekutý, na 5 použití", 9.90m, status: ProductStatus.Active),
            P(Guid.Parse("6d29547a-348f-51a0-8ec4-bdda9d30234c"), "Mlýnek Kompakt — náhradní kameny", "Ukončená řada příslušenství", 19.90m, status: ProductStatus.Inactive)
        );
        db.SaveChanges();
    }

    private static DateOnly Roasted(int daysAgo) => DateOnly.FromDateTime(DateTime.Now.AddDays(-daysAgo));

    private static Product P(Guid id, string name, string description, decimal price, ProductStatus status = ProductStatus.Draft,
        DateOnly? roastedOn = null, string? origin = null, string? imageUrl = null) =>
        new()
        {
            Id = id, Name = name, Description = description, Price = new Price(price, "EUR"), Status = status,
            RoastedOn = roastedOn, Origin = origin, ImageUrl = imageUrl,
        };
}
