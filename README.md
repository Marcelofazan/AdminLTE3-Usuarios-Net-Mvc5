## 🌐 AdminLTE3-Usuarios-Net-Mvc5
Exemplo de CRUD cadastro de Usuarios com renderização AdminLTE3 em C# ASP.NET .NETFramework MVC5 com banco de dados MySQL.

#### 🎨 Aqui está uma demonstração do projeto
<img width="1339" height="612" alt="579246093-5e51fc89-102f-4532-8472-ee729953bac1" src="https://github.com/user-attachments/assets/5d9733d0-801b-4e76-a06b-274a220b23ba" />

#### 📋 O que você vai encontrar neste projeto
| Tecnologia | Descrição |
|-----------|-----------|
| **AdminLTE** | Template de painel administrativo (Dashboard) de código aberto construído com o framework Bootstrap. |
| **Bootstrap4** | Famework front-end de códigos prontos em HTML, CSS e JavaScript para criar sites e interfaces web responsivas |
| **DataTables** | Usada para transformar tabelas HTML simples em componentes altamente interativos com jQuery DataTables |
| **Dicionário de Dados** | Armazenamento de coleções de pares (chave-valor), permitindo busca e recuperação de dados |
| **Transaction** | Uma transação em C# (e em bancos de dados) é um grupo de comandos executados juntos.|

#### 💬 Requisitos do Projeto
- Para executar a aplicação é necessário executar o Script do MySQL.
- Baixar Pacote de Distribuição de Download da biblioteca e descompactar [AdminLTE](https://github.com/ColorlibHQ/AdminLTE/archive/refs/tags/v3.2.0-rc.zip)

Criar uma nova pasta chamada **adminlte** no Solution do Projeto
- Acessar o diretorio na pasta AdminLTE-3.2.0-rc /dist ->  Arrastar as pastas (css), (img) e (js) e Colar dentro da pasta adminlte
- Acessar AdminLTE-3.2.0-rc /plugins -> Arrastar a pasta (plugins) e Colar dentro da pasta adminlte

Ficara com a seguinte estrutura:

**Solution** Pasta na Raiz do Projeto 
```bash
adminlte
|-------|
        |-------| /css
        |-------| /img 
        |-------| /js
        |-------| /plugins
```

#### ⚠️ String de conexão do banco
Modifique a string de conexão no arquivo **Web.config**, no trecho indicado:

```bash
server=127.0.0.1;userid=root;password=[SUASENHA];database=adminlte;persistsecurityinfo=True;
```
O script para criação da tabela do exemplo encontra-se na pasta **Database**.
