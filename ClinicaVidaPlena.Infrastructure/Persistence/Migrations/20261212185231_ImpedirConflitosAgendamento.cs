using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ClinicaVidaPlena.Infrastructure.Persistence.Migrations
{
    public partial class ImpedirConflitosAgendamento : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                CREATE EXTENSION IF NOT EXISTS btree_gist;

                ALTER TABLE agendamentos
                ADD CONSTRAINT ex_agendamentos_profissional
                EXCLUDE USING GIST (
                    "ProfissionalId" WITH =,
                    tstzrange("DataInicio", "DataFim", '[)') WITH &&
                ) WHERE ("Status" <> 5);

                ALTER TABLE agendamentos
                ADD CONSTRAINT ex_agendamentos_paciente
                EXCLUDE USING GIST (
                    "PacienteId" WITH =,
                    tstzrange("DataInicio", "DataFim", '[)') WITH &&
                ) WHERE ("Status" <> 5);
                """);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                ALTER TABLE agendamentos
                DROP CONSTRAINT IF EXISTS ex_agendamentos_profissional;

                ALTER TABLE agendamentos
                DROP CONSTRAINT IF EXISTS ex_agendamentos_paciente;
                """);
        }
    }
}
