using Microsoft.EntityFrameworkCore;
using NetCoreSeguridadEmpleados.Data;
using NetCoreSeguridadEmpleados.Models;

namespace NetCoreSeguridadEmpleados.Repository
{
    public class RepositoryHospital
    {
        private HospitalContext context;

        public RepositoryHospital(HospitalContext context)
        {
            this.context = context;
        }

        public async Task<List<Empleado>> GetEmpleadosAsync()
        {
            return await this.context.Empleado.ToListAsync();
        }

        public async Task<Empleado> FindEmpleadoAsync(int idempleado)
        {
            return await this.context.Empleado.FirstOrDefaultAsync(x => x.IdEmpleado == idempleado);
        }

        public async Task<List<Empleado>> GetEmpleadosDepartamentoAsync(int iddepartamento)
        {
            return await this.context.Empleado.Where(x => x.IdDEpartamento == iddepartamento).ToListAsync();
        }

        public async Task UpdateSalarioDepartamento(int iddepartamento, int incremento)
        {
            List<Empleado> empleados = await this.GetEmpleadosDepartamentoAsync(iddepartamento);
            foreach (Empleado emp in empleados)
            {
                emp.Salario += incremento;
            }
            await this.context.SaveChangesAsync();
        }

        public async Task<Empleado> LogInEmpleadoAsync(string apellido, int idEmpleado)
        {
            Empleado empleado = await this.context.Empleado.FirstOrDefaultAsync(x => x.Apellido == apellido && x.IdEmpleado == idEmpleado);
            return empleado;
        }

        public async Task DeleteEmpleadoAsync(int id)
        {
            Empleado emp = await this.FindEmpleadoAsync(id);
            if (emp != null)
            {
                this.context.Empleado.Remove(emp);
                await this.context.SaveChangesAsync();
            }
        }

        public bool FindEmpleadoSubordinados(int dir)
        {
            return this.context.Empleado.Any(x => x.dir == dir);
        }
    }
}
