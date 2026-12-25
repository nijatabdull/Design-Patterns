using DesignPattern.Console.NullObject;

ProductRepository productRepository = new ProductRepository();

IEntity entity =  productRepository.First(-2);


Console.WriteLine(entity.Id);

Console.WriteLine();