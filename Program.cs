// Program.cs
using ProductGraphQLAPI.Services;
using ProductGraphQLAPI.GraphQL;
using GraphQL.Server.Ui.Playground;

var builder = WebApplication.CreateBuilder(args);

// Registrar serviços
builder.Services.AddSingleton<IProductService, ProductService>();

// Configurar GraphQL
builder.Services
    .AddGraphQLServer()
    .AddQueryType<ProductQueries>()
    .AddMutationType<ProductMutations>()
    .AddProjections()
    .AddFiltering()
    .AddSorting();

// CORS para desenvolvimento
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Configurar pipeline
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

app.UseCors();
app.UseRouting();

// GraphQL endpoint
app.MapGraphQL("/graphql");

// GraphQL Playground
if (app.Environment.IsDevelopment())
{
    app.UseGraphQLPlayground("/playground", new PlaygroundOptions
    {
        GraphQLEndPoint = "/graphql"
    });
    
    Console.WriteLine("GraphQL Playground configurado em: /playground");
    Console.WriteLine("GraphQL endpoint configurado em: /graphql");
}

app.Run();