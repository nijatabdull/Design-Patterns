using DesignPattern.Console.NullObject;

ProductRepository productRepository = new ProductRepository();

IEntity entity =  productRepository.First(-2);
// test-force // with amend

Console.WriteLine(entity.Id);

Console.WriteLine();