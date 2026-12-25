using DesignPattern.Console.NullObject;

ProductRepository productRepository = new ProductRepository();

IEntity entity =  productRepository.First(-2);
// test-force // anan

Console.WriteLine(entity.Id);

Console.WriteLine();