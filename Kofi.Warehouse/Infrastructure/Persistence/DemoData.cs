using Kofi.Warehouse.Domain.Products;
using Marten;

namespace Kofi.Warehouse.Infrastructure.Persistence;

internal static class DemoData
{
    // The stock and the purchase price the accountant counted when the
    // warehouse switched to event sourcing: the first event of every stream.
    private static readonly (string Id, int Quantity, decimal UnitCost)[] Counted =
    [
        ("3f2a8c61-5d4e-4b7a-9e1c-0a6b2d8f4e11", 120, 6.20m),
        ("7c1e9b42-0f3d-4a6e-8b25-d4f1a9c3e522", 140, 5.80m),
        ("d3a7e2c5-8b14-4f69-a0d2-6c5e1b9f4a71", 80, 7.40m),
        ("6e0b9f37-c2a8-4d15-b7e4-0f3a8d6c2e92", 80, 8.10m),
        ("b5d84e17-2a9c-4f3b-a6e0-91c7f2d5b833", 60, 9.30m),
        ("e9a6c3d0-7b1f-4e85-9d42-3f0b8a6c1d44", 4, 6.90m),
        ("1d7f0a95-c4e2-4b68-8a3d-6e9c2f1b7a55", 300, 2.10m),
        ("5a3e8d26-9f1b-4c7e-b0a4-2d6f8e1c9b66", 260, 3.40m),
        ("8e2b5f19-3c7a-4d0e-91b6-a4f2c8e5d077", 18, 24.00m),
        ("6b0e3f84-2d7a-4c19-9e56-b1a8d4c7f2e0", 80, 4.60m),
        ("2c9d4a70-e6b3-4f81-8d5c-7b1e3a9f6088", 40, 12.90m),
        ("f4b1c7e8-5a2d-4e93-b7f0-c3e9d6a2b199", 12, 31.00m),
        ("9b6e2d53-1f8c-4a07-a5e3-8d4b0c7f2e1a", 70, 6.70m),
        ("c8f3a1b4-6d9e-4c25-8e71-5b2a0f9d3c2b", 3, 14.20m),
        ("3ac41d59-d8a3-4183-8603-89d056e80530", 50, 7.90m),
        ("9c588730-07eb-44c7-a890-849ff7a87e20", 90, 6.10m),
        ("9c955e03-5a9b-4c47-8d5f-0207e5b79aa9", 25, 21.50m),
        ("cf107d59-9aac-4016-a92d-090fbf276263", 40, 6.60m),
        ("8df29bf0-07e5-51a2-b139-71ba02004d9e", 70, 7.80m),
        ("8b80d540-c4f3-5761-b6c4-e5ae1fe599be", 45, 6.60m),
        ("9b8ee2ec-f7a9-57aa-b6bb-f19bb56a4706", 25, 6.90m),
        ("35beba77-2f5b-58f2-af55-2bd619e9deca", 30, 8.40m),
        ("014c1dc9-aecf-5206-a77d-b2efaba1ce6f", 0, 8.10m),
        ("0203c697-b907-5c79-870c-dfa83d9437c1", 60, 6.20m),
        ("795eb711-fb23-519d-9eb3-42da5a609860", 35, 18.50m),
        ("36488ed6-2759-503e-a327-8bf489886187", 120, 4.70m),
        ("631057a6-be21-59c2-9cfd-843376b007c9", 80, 4.50m),
        ("ed0baea4-81b6-51f4-bca6-0d4228d8b7d0", 40, 6.70m),
        ("049f4a8f-cf07-5c7a-aec6-50d7855d6b92", 55, 7.10m),
        ("a0093035-ba2a-5d3e-9a11-804ad636a39b", 20, 7.90m),
        ("3a1dbd86-ad7a-5a31-9b35-2670546dd609", 0, 8.60m),
        ("624de3b3-d666-5cbf-94fa-bc659716cf83", 65, 5.80m),
        ("0bf28144-0602-5f97-8ca6-3867317aa051", 15, 8.90m),
        ("642a86d8-244e-53ac-bfa1-d2b1e9f762af", 40, 6.00m),
        ("40951f6e-2e3a-5c5c-90d0-5ac336ff3479", 0, 17.50m),
        ("78c59dae-cd2b-5608-8b10-c527dbf4b4cb", 50, 5.70m),
        ("25e6c51c-827f-5fee-83cd-26b83650654a", 75, 5.90m),
        ("c05c5002-ea80-59d7-9832-97591ad5b89e", 35, 7.20m),
        ("bc9ae600-ea35-5502-9e30-8ffa28e400af", 3, 7.30m),
        ("231278ce-269c-53e6-96b5-c237f90c4623", 0, 7.00m),
        ("20967da6-21f6-5d0e-bee0-b793f53629a4", 45, 5.90m),
        ("f3665af0-748d-56fb-9e40-9cfcee03a432", 60, 6.30m),
        ("d9f382df-79a5-5833-98e8-cbf58eca8695", 25, 6.50m),
        ("e0bb6c88-349b-5d6c-8e94-ac155028cd8e", 40, 5.60m),
        ("07dc8169-ac66-5722-97cb-558ea55c81fb", 30, 9.50m),
        ("b80dc227-0652-5d85-9c42-93cec0d923ea", 4, 15.00m),
        ("8a53b820-c825-540a-8044-981160f2d1d2", 90, 13.20m),
        ("2a4da38a-75d2-5f0d-97bb-281879a12ded", 110, 4.60m),
        ("684f5661-568d-500e-8c05-f23e64cd93bb", 70, 5.30m),
        ("fda426bf-0744-5ae0-bccb-f2823c1a205e", 60, 4.20m),
        ("7326e10f-e8e3-5835-9a16-d2026ba014f7", 240, 2.20m),
        ("08cd70c4-f472-5ec2-a7ea-723479c46568", 150, 2.30m),
        ("2af26cc2-6adf-5392-a023-445c1df21c33", 130, 2.60m),
        ("60077c6e-9811-5c57-99ae-b28b6d4635a1", 60, 10.50m),
        ("cc860bf7-12df-594e-ac3c-ff23eb4d303d", 18, 2.10m),
        ("01e2117a-0c2d-5483-9a90-45d0dc0665a1", 45, 4.60m),
        ("fa22a1ef-ea20-518f-910a-100d56272cdb", 20, 8.80m),
        ("682ed162-f883-519c-9566-9a7fac8a1c12", 60, 3.40m),
        ("b562e756-f384-5ca6-88b3-7e246cd7339b", 55, 3.00m),
        ("0fa89965-b053-5281-b3fc-00a940991592", 25, 22.00m),
        ("88f4ce15-44fd-57ec-9e91-fb239a61c647", 30, 14.50m),
        ("db1a287c-51a9-5121-b98c-49b0f216e7fd", 35, 11.90m),
        ("a8fe799d-7202-5ec0-affd-301c6c8e15bc", 12, 27.00m),
        ("d3ffce77-31d3-5dce-8337-83a6df73547b", 0, 5.80m),
        ("ce4b5cff-1608-5c0f-80ed-d1468e35c5ec", 10, 18.00m),
        ("ecd53f98-0024-5643-b478-82fcaf3e609b", 40, 3.60m),
        ("fe556d18-6be4-5b1c-a0ce-514d090cf036", 28, 17.50m),
        ("33bb547d-07de-5371-95e4-3356cfc5b018", 6, 112.00m),
        ("4c6649ed-9c8e-5f86-8ad8-8588ef04c3dd", 14, 44.00m),
        ("7b92180d-5be9-571a-99a8-c2ab051f4fe0", 20, 10.50m),
        ("093ff171-3ab2-5fc3-b31a-46af18d0c8ab", 25, 7.80m),
        ("c8bc66ea-f811-50cd-a755-83e04b73d70d", 15, 13.00m),
        ("03112595-a03d-5b75-953b-b84226c02b38", 40, 9.20m),
        ("609bed3c-29b4-59f0-926d-da60624542be", 50, 5.50m),
        ("af95140c-9b3f-57e9-b4d5-7916da77057d", 35, 6.80m),
        ("d9bde600-74f0-51ca-82d8-4372a8d786d4", 45, 4.30m),
        ("6d29547a-348f-51a0-8ec4-bdda9d30234c", 5, 9.00m),
    ];

    public static async Task Seed(IDocumentSession session, CancellationToken ct)
    {
        if (await session.Events.FetchStreamStateAsync(Guid.Parse(Counted[0].Id), ct) != null)
        {
            return;
        }

        foreach (var (id, quantity, unitCost) in Counted)
        {
            var productId = Guid.Parse(id);
            session.Events.StartStream<Product>(productId,
                new StockCounted(productId, quantity, unitCost, Product.DefaultShelfLocation));
        }

        await session.SaveChangesAsync(ct);
    }
}
