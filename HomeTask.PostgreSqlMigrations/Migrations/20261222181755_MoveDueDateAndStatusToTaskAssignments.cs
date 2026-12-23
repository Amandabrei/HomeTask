using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HomeTask.PostgreSqlMigrations.Migrations
{
    /// <inheritdoc />
    public partial class MoveDueDateAndStatusToTaskAssignments : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // 1. Adiciona os novos campos temporariamente como opcionais.
            migrationBuilder.AddColumn<DateOnly>(
                name: "DueDate",
                table: "TaskAssignments",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "TaskAssignments",
                type: "integer",
                nullable: true);

            // 2. Preserva os dados existentes:
            // cada atribuição recebe a data e o status da sua tarefa original.
            migrationBuilder.Sql(
                """
                UPDATE "TaskAssignments" AS assignment
                SET
                    "DueDate" = task."DueDate",
                    "Status" = task."Status"
                FROM "Tasks" AS task
                WHERE task."Id" = assignment."TaskListId";
                """);

            // 3. Torna os novos campos obrigatórios.
            migrationBuilder.AlterColumn<DateOnly>(
                name: "DueDate",
                table: "TaskAssignments",
                type: "date",
                nullable: false,
                oldClrType: typeof(DateOnly),
                oldType: "date",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "Status",
                table: "TaskAssignments",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            // 4. Remove os campos antigos somente depois de copiar os dados.
            migrationBuilder.DropColumn(
                name: "DueDate",
                table: "Tasks");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "Tasks");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // 1. Recria os campos antigos como opcionais.
            migrationBuilder.AddColumn<DateOnly>(
                name: "DueDate",
                table: "Tasks",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "Tasks",
                type: "integer",
                nullable: true);

            // 2. Recupera os valores da atribuição mais recente de cada tarefa.
            // Tarefas sem atribuições recebem os valores padrão históricos.
            migrationBuilder.Sql(
                """
                UPDATE "Tasks" AS task
                SET
                    "DueDate" = COALESCE(
                        (
                            SELECT assignment."DueDate"
                            FROM "TaskAssignments" AS assignment
                            WHERE assignment."TaskListId" = task."Id"
                            ORDER BY assignment."AssignedAt" DESC, assignment."Id" DESC
                            LIMIT 1
                        ),
                        DATE '0001-01-01'
                    ),
                    "Status" = COALESCE(
                        (
                            SELECT assignment."Status"
                            FROM "TaskAssignments" AS assignment
                            WHERE assignment."TaskListId" = task."Id"
                            ORDER BY assignment."AssignedAt" DESC, assignment."Id" DESC
                            LIMIT 1
                        ),
                        0
                    );
                """);

            // 3. Restaura a obrigatoriedade dos campos antigos.
            migrationBuilder.AlterColumn<DateOnly>(
                name: "DueDate",
                table: "Tasks",
                type: "date",
                nullable: false,
                oldClrType: typeof(DateOnly),
                oldType: "date",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "Status",
                table: "Tasks",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            // 4. Remove os campos do modelo novo.
            migrationBuilder.DropColumn(
                name: "DueDate",
                table: "TaskAssignments");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "TaskAssignments");
        }
    }
}
