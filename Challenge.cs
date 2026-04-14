// ============================================================
// DESAFIO 1.3 — Indentation and Code Style
// ============================================================
// Este código tem problemas sérios de formatação e nesting.
// Sua missão: refatore para no máximo 2 níveis de indentação,
// com estilo uniforme (Allman), espaçamento correto e
// linhas de tamanho razoável.
//
// Dicas:
// - Use early return / guard clauses
// - Extraia o corpo de loops para métodos
// - Quebre parâmetros longos em múltiplas linhas
// - Separe blocos lógicos com linhas em branco
// - Mantenha UM estilo de chaves
//
// Crie o arquivo ChallengeSolved.cs com sua solução.

namespace IndentationCodeStyle.Challenge;

public class ReportGenerator
{
    public List<ReportRow> Generate(List<Employee> employees, DateTime start, DateTime end, string department, bool includeInactive, decimal bonusThreshold, string sortBy) {
        var rows = new List<ReportRow>();
        if (employees != null) {
            foreach (var emp in employees) {
                if (emp.Department == department || department == "ALL") {
                    if (emp.IsActive || includeInactive)
                    {
                        var hours = 0.0;
                        foreach (var entry in emp.TimeEntries){
                            if(entry.Date >= start && entry.Date<=end)
                            {
                                if (entry.Type == "Regular") {
                                    hours += entry.Hours;
                                } else if(entry.Type == "Overtime"){
                                    hours += entry.Hours * 1.5;
                                } else if (entry.Type == "Holiday")
                                {
                                    hours += entry.Hours * 2.0;
                                }
                            }
                        }
                        var salary=emp.HourlyRate * (decimal)hours;
                        var bonus = 0m;
                        if(salary > bonusThreshold){
                            bonus=salary * 0.10m;
                        }
                        rows.Add(new ReportRow { Name = emp.Name, Department = emp.Department, TotalHours = hours, Salary = salary, Bonus = bonus });
                    }
                }
            }
        }
        if (sortBy == "name") { rows = rows.OrderBy(r => r.Name).ToList(); }
        else if(sortBy == "salary"){ rows = rows.OrderByDescending(r => r.Salary).ToList(); }
        else if (sortBy == "hours")
        {
            rows = rows.OrderByDescending(r => r.TotalHours).ToList();
        }
        return rows;
    }
}

public class ReportRow
{
    public string Name { get; set; }
    public string Department { get; set; }
    public double TotalHours { get; set; }
    public decimal Salary { get; set; }
    public decimal Bonus { get; set; }
}
