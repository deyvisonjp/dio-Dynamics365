using System;
using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Query;

namespace PluginsTreinamentoDio
{
    public class CreateDefaultAlunoPlugin : IPlugin
    {
        public void Execute(IServiceProvider serviceProvider)
        {
            var context = (IPluginExecutionContext)serviceProvider.GetService(typeof(IPluginExecutionContext));
            var serviceFactory = (IOrganizationServiceFactory)serviceProvider.GetService(typeof(IOrganizationServiceFactory));
            var service = serviceFactory.CreateOrganizationService(context.UserId);

            try
            {
                // Criar aluno padrão
                Entity aluno = new Entity("treina_aluno");
                aluno["treina_name"] = "Aluno Padrão";
                aluno["treina_email"] = "default@teste.com";
                aluno["treina_datacriacao"] = DateTime.UtcNow;

                Guid id = service.Create(aluno);

                // Retorno da API (opcional)
                context.OutputParameters["AlunoId"] = id;
            }
            catch (Exception ex)
            {
                throw new InvalidPluginExecutionException("Erro ao criar Aluno padrão: " + ex.Message);
            }
        }
    }
}