using Ecommerce.API.Models;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.API.Data;

public class ApplicationDbContext(DbContextOptions options) : DbContext(options) {
    public DbSet<Cliente> Clientes { get; set; }
    public DbSet<Telefone> Telefones { get; set; }
    public DbSet<Email> Emails { get; set; }
    public DbSet<Funcionario> Funcionarios { get; set; }
    public DbSet<Produto> Produtos { get; set; }
    public DbSet<Estoque> Estoques { get; set; }
    public DbSet<Atendimento> Atendimentos { get; set; }
    public DbSet<Compra> Compras { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder) {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Produto>(entity => {
            entity.ToTable("tb_prod_produto");
            entity.HasKey(p => p.ProdId);
            entity.Property(p => p.ProdId).HasColumnName("prod_id");
            entity.Property(p => p.ProdName).HasColumnName("prod_nome");
            entity.Property(p => p.ProdDescricao).HasColumnName("prod_descricao");
            entity.Property(p => p.ProdPrecoDeVenda).HasColumnName("prod_precoDeVenda");
            entity.Property(p => p.ProdQtd).HasColumnName("prod_qtd");
        });

        modelBuilder.Entity<Cliente>(entity => {
            entity.ToTable("cliente");
            entity.HasKey(c => c.CodCliente);
            entity.Property(c => c.CodCliente).HasColumnName("cod_cliente");
            entity.Property(c => c.Nome).HasColumnName("nome");
            entity.Property(c => c.Cep).HasColumnName("cep");
            entity.Property(c => c.Rua).HasColumnName("rua");
            entity.Property(c => c.NumeroCasa).HasColumnName("numerocasa");
        });

        modelBuilder.Entity<Telefone>(entity => {
            entity.ToTable("telefone");
            entity.HasKey(t => t.CodTelefone);
            entity.Property(t => t.CodTelefone).HasColumnName("cod_telefone").ValueGeneratedNever();
            entity.Property(t => t.Numero).HasColumnName("numero");
            entity.Property(t => t.CodCliente).HasColumnName("cod_cliente");
        });

        modelBuilder.Entity<Email>(entity => {
            entity.ToTable("email");
            entity.HasKey(e => e.CodEmail);
            entity.Property(e => e.CodEmail).HasColumnName("cod_email").ValueGeneratedNever();
            entity.Property(e => e.EmailEndereco).HasColumnName("email");
            entity.Property(e => e.CodCliente).HasColumnName("cod_cliente");
        });

        modelBuilder.Entity<Funcionario>(entity => {
            entity.ToTable("tb_fuc_funcionarios");
            entity.HasKey(f => f.FucId);
            entity.Property(f => f.FucId).HasColumnName("fuc_id");
            entity.Property(f => f.FucNome).HasColumnName("fuc_nome");
            entity.Property(f => f.FucSalario).HasColumnName("fuc_salario");
            entity.Property(f => f.FucCargo).HasColumnName("fuc_cargo");
            entity.Property(f => f.FucDataContratacao).HasColumnName("fuc_datacontratacao");
        });

        modelBuilder.Entity<Estoque>(entity => {
            entity.ToTable("tb_est_estoque");
            entity.HasKey(e => e.EstId);
            entity.Property(e => e.EstId).HasColumnName("est_id");
            entity.Property(e => e.EstQuantidade).HasColumnName("est_quantidade");
            entity.Property(e => e.FucId).HasColumnName("fuc_id");
            entity.Property(e => e.ProdId).HasColumnName("prod_id");
        });

        modelBuilder.Entity<Atendimento>(entity => {
            entity.ToTable("tb_ate_atendimento");
            entity.HasKey(a => a.AteId);
            entity.Property(a => a.AteId).HasColumnName("ate_id");
            entity.Property(a => a.DataAtendimento).HasColumnName("datatendimento");
            entity.Property(a => a.CodCliente).HasColumnName("cod_cliente");
            entity.Property(a => a.FucId).HasColumnName("fuc_id");
        });

        modelBuilder.Entity<Compra>(entity => {
            entity.ToTable("tb_cop_compra");
            entity.HasKey(c => c.CopId);
            entity.Property(c => c.CopId).HasColumnName("cop_id");
            entity.Property(c => c.CopDataCompra).HasColumnName("cop_datacompra");
            entity.Property(c => c.CodCliente).HasColumnName("cod_cliente");
            entity.Property(c => c.ProdId).HasColumnName("prod_id");
            entity.Property(c => c.AteId).HasColumnName("ate_id");
            
            entity.HasOne(c => c.Cliente)
                .WithMany()
                .HasForeignKey(c => c.CodCliente);
            entity.HasOne(c => c.Produto)
                .WithMany()
                .HasForeignKey(c => c.ProdId);
            entity.HasOne(c => c.Atendimento)
                .WithMany()
                .HasForeignKey(c => c.AteId);
        });
    }
}
