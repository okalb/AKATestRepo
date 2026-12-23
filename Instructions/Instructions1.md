@lab.Title

<details>
<summary>**NVDA (Screen Reader) Setup & Access** (select to expand) </summary>

**To start NVDA**

- Sign in to your lab desktop:

    - +++@lab.VirtualMachine(Win11-Pro-Base).Username+++
    - +++@lab.VirtualMachine(Win11-Pro-Base).Password+++

- Select **Start NVDA**.

@lab.Activity(Automated3)

>[!Note] You should hear a chime, then you'll see the **Welcome to NVDA!** prompt.

**To stop NVDA**
@lab.Activity(Automated17)
</details>


**Please enter your own Microsoft alias (without the @microsoft.com) in the field below before starting the lab**. This information is required to correctly associate your activity with your learner record and ensure your completion is accurately captured and reported. For data integrity and compliance reasons, learners may only enter their own alias. After completing the lab, please allow up to five business days for all reporting systems to fully reflect your completion.

@lab.ActivityGroup(aliascapture)

===
## Survey

@lab.ActivityGroup(initialsurvey)

===
# Work IQ: My next meeting is starting. What still needs my attention? - Hands-on Lab 
 
**The estimated time to complete this lab is 90 minutes.**

## Lab: Work context in Copilot Studio

### Overview

This lab shows how an agent grounded in Microsoft 365 work context helps a store manager pick up the work that still needs her attention between meetings, and hand it off without assigning the same work twice.

You build a **Microsoft Copilot Studio** agent that uses Microsoft 365 tools for Outlook mail, Calendar, Teams and Word. These tools give the agent the work context it needs: meetings, Teams chats, email, calendars and files. A connected, read-only **Fabric data agent** answers questions about orders stored in **Microsoft Fabric**.

---

## Business context

**What are the benefits of grounding an agent in work context, and what do we want to achieve?**

Agents that use work context from Microsoft 365 enable organizations to:

* **Reduce response time** - From hours to minutes by bringing the right context to the person who must act
* **Eliminate manual handoffs** - Actions execute directly across Microsoft 365
* **Avoid duplicate work** - Existing commitments are checked before anything is assigned
* **Maintain human oversight** - Critical decisions still require approval
* **Ensure transparency** - Every message, invitation and update can be verified

---

## The Challenge

Store managers like **Ashley** frequently face unexpected workforce disruptions between back-to-back meetings.

When a team member becomes unavailable, managers often need to:

- Recall what they agreed to do in the last meeting
- Check who has already offered to help
- Identify the work that still needs an owner
- Check availability before assigning work
- Notify the person, schedule the time and record the decision

These activities are spread across meeting notes, Teams, email, calendars and operational systems. That creates delays and makes it easy to assign the same work twice.

---

## The Scenario: My next meeting is starting. What still needs my attention?

**Ashley** (Store Manager) leaves Zava's morning store huddle and goes straight into a regional managers' call. **Robin** is out sick for two days, and Ashley agreed in the huddle to arrange coverage. **Ryan** has already posted in Teams that he'll take Robin's morning orders. Ashley needs to hand off what's left without assigning Ryan the same work twice.

Working as Ashley, you:

1. **Build** a read-only **Order Coverage** data agent over Zava's order data in Microsoft Fabric.
1. **Build** a **Handoff** agent in Copilot Studio with Microsoft 365 tools, and connect Order Coverage to it.
1. **Simulate** Ashley's morning: the huddle, Robin's sick leave and Ryan's offer in Teams.
1. **Ask** Handoff what still needs Ashley's attention and which orders still need coverage, and review its proposed handoff.
1. **Approve and send** the remaining handoff, and verify it in Teams and Outlook.
1. **Check** what is still pending and **document** the coverage procedure in Word.

---

## Personas in this lab

| Persona | Role | Task |
|---------|------|------|
| **Ashley** | Store Manager | Reviews the proposed handoff and approves it |
| **Ryan** | Store Associate | Already committed to Robin's morning orders. Receives the remaining handoff |
| **Robin** | Store Associate | Out sick for two days |
| **Handoff** | Copilot Studio agent with Microsoft 365 tools | Recovers commitments, proposes and sends the handoff |
| **Order Coverage** | Fabric data agent connected to Handoff, read-only | Returns Robin's open orders from Fabric |

---

## Key concepts

### **Microsoft 365 tools in Copilot Studio**

Copilot Studio agents can use Microsoft 365 tools, such as Mail, Calendar, Teams and Word, to read and act on work content as the signed-in user. You add only the tools your scenario needs.

### **Connected agents**

A Copilot Studio agent can connect to another agent and delegate a task to it. The agent decides when to delegate based on the connected agent's description and your instructions.

### **Fabric data agent**

A Fabric data agent answers natural-language questions over Lakehouse data. Copilot Studio connects to it as an external agent.

### **Human approval**

The Handoff agent proposes the assignment, message, invitation and notes update, and doesn't send anything until Ashley approves. Zava requires approval when more than 20 orders are affected.

===
# Exercise 1: Build the Order Coverage data agent in Fabric

A dedicated **Microsoft Fabric** workspace holds Zava's order data in a **Lakehouse**. In this exercise, you load the order data and build a **Fabric data agent** that answers questions over it. In the next exercise, you connect this data agent to Handoff as the read-only **Order Coverage** agent.

## Outcome

- Fabric workspace and Lakehouse created, and order data loaded
- Order Coverage data agent created and published
- Robin's outstanding orders and their total amount recorded for later comparison

### Task 1.1: Sign in to Microsoft Fabric

1. [] Sign in to the lab desktop using **LabUser** and +++@lab.VirtualMachine(Win11-Pro-Base).Password+++.

1. [] In Microsoft Edge, connect to `https://app.fabric.microsoft.com/home?experience=fabric-developer`

1. [] If the Fabric sign in screen appears, enter the following information:

	!IMAGE[Fabric.png](instructions367075/Fabric.png)

    | Object | Value |
    | -------- | -------- |
    | Email | `@lab.CloudPortalCredential(Ashley).Username` |
    | TAP | `@lab.CloudPortalCredential(Ashley).AccessToken` |

1. [] If prompted with "Stay signed in?" select **Yes** and proceed.

    >[!Note] If you receive a message that **You've selected Microsoft Fabric free**, select **Continue**.
	!IMAGE[2m04cjde.png](instructions345319/2m04cjde.png)
	At the Fabric free window, create your account pages, enter any information, and select **Get Started**.

	>[!Note] You can safely ignore any notifications about Microsoft Fabric (Free) license being assigned.

### Task 1.2: Set up a Fabric workspace

1. [] You should be able to find a New Workspace tile near the upper-left area of the screen. Select it to open the **Create a workspace** pane on the right side.
   
	!IMAGE[8g82u4mq.png](instructions344992/8g82u4mq.png)

1. [] In the **Create a workspace** pane, in the **Name** field, enter `workspace@lab.LabInstance.Id`.
   
	!IMAGE[bysvn2ik.png](instructions344992/bysvn2ik.png)

	>[!Note] You can safely ignore any messages about **PREMIUM CAPACITY SETTINGS**.

1. [] Select **Advanced** and move down to see the License mode. Ensure that **Fabric** is selected.

	!IMAGE[k1mwhjcz.png](instructions344992/k1mwhjcz.png)
    
1. [] Next, select the green **Apply** button at the lower left of the **Create a workspace** pane.
   
	!IMAGE[gse1xrsm.png](instructions344992/gse1xrsm.png)

1. [] On the following page, you may get a pop-up window titled "Introducing task flows (preview)". Select the green **Got it** button.
   
	!IMAGE[hth7guac.png](instructions344992/hth7guac.png)

### Task 1.3: Build a Lakehouse
In this task of the workshop, you'll be creating a Lakehouse.

1. [] Select the **Workspaces** option and choose the **workspace@lab.LabInstance.Id** workspace.

    !IMAGE[Workspace11.png](instructions345319/Workspace11.png)
   
1. [] Select **+ New item** and select `Lakehouse` from the available options.

	!IMAGE[Lakehouse11.png](instructions345319/Lakehouse11.png)      

1. [] In the **New Lakehouse** dialog, enter `Retail_Lakehouse_@lab.LabInstance.Id` for the **Name**, and ensure the **Lakehouse schemas** option is enabled.

1. [] Select **Create**.

    !IMAGE[Lakehouse](instructions344992/LakehouseName.png)

    >[!Note] Wait for the Lakehouse to be successfully provisioned. Once created, the Lakehouse will open automatically.

1. [] Verify the following components are available:
   - **Tables** section
   - **Files** section

    ![BlankLakehouse](instructions344992/BlankLakehouse.png)

    >[!Note] Both **Tables** and **Files** sections are empty.

1. [] To upload files, select **...** in the **Files** section. Hover over the **Upload** option and select the **Upload files** option.

    !IMAGE[FileSelection](instructions344992/FileSelection.png)

1. [] **Select** the folder icon at the right side to choose a file path.

    !IMAGE[Fileimg.png](instructions348376/Fileimg.png)

1. [] To browse the files from your virtual machine, open File Explorer. Select the address bar and enter the path `C:\FabricIQLab\Ontology`.

    !IMAGE[qkfipn1a.png](instructions345319/qkfipn1a.png)

1. [] Select **all files** from this folder and select **Open** to proceed.
 
 	!IMAGE[file1.png](instructions345319/file1.png)

1. [] Select **Upload**.
    - **retail_ontology_package.iq** 
    - **fabriciq_ontology_accelerator-0.1.0-py3-none-any.whl**
    - **Zava Black Friday Return Policy**

    !IMAGE[SelectAllFiles](instructions344992/SelectAllFiles.png)
   
1. [] Close the upload window once these files have been uploaded.

    !IMAGE[CurrentUploads](instructions344992/CurrentUploads.png)

1. [] Now, the **Files** section of the Lakehouse has all three files. 

    !IMAGE[LakehouseWithFiles](instructions344992/LakehouseWithFiles.png)

### Task 1.4: Load data into the Lakehouse

#### Step 1: Import notebook 

1. [] Navigate to your **Fabric workspace**.
    
    !IMAGE[Workspace11.png](instructions345319/Workspace11.png)

1. [] On the workspace homepage, select the **Import** option.

1. [] From the available options, select **Notebook**. 

1. [] Choose **From this computer** as the source.

    !IMAGE[Notebookimport](instructions344992/Notebookimport.png) 

1. [] Select **Upload** to import the notebook.

    !IMAGE[UploadNotebook](instructions344992/UploadNotebook.png) 

1. [] To browse the notebooks from your virtual machine, open File Explorer. Select the address bar, enter the path `C:\FabricIQLab\Notebooks`, then select the **Generate Lakehouse Data** notebook file and select the **Open** button.

     !IMAGE[NBImportNew.png](instructions345319/NBImportNew.png) 

1. [] After upload, the notebook will be listed in the workspace area.

    !IMAGE[NBImportNew1.png](instructions345319/NBImportNew1.png)

#### Step 2: Execute notebook

1. [] Select on **Generate Lakehouse Data** notebook from the list.
  
     !IMAGE[Notebook1.png](instructions348376/Notebook1.png)

1. [] The notebook will open in a different tab without binding with any datastore (Lakehouse).

    !IMAGE[NotebookwithoutLakehouse](instructions348376/NBwoutlakehouse.png) 

1. [] Select **Add data items** and select **From OneLake catalog** to open OneLake areas.

    !IMAGE[Choosedata](instructions348376/choosedata.png) 

1. [] Select on the **Filter** option in the **OneLake Catalog**, In the filter pane, select **Lakehouse**, Choose the   **Retail_Lakehouse_@lab.LabInstance.Id** Lakehouse that was created previously and select **Add**.

    !IMAGE[52qosf37.png](instructions351375/52qosf37.png)

1. [] Now, the selected **Lakehouse** will be bound with the notebook.

    !IMAGE[lakehousebind](instructions348376/lakehousebind.png) 

1. [] Move down to the **5th** cell.

	!IMAGE[qh937xi7.png](instructions348376/qh937xi7.png)

1. [] In the **5th** cell, replace the existing names with the following:

    | Object | Value |
    | -------- | -------- |
    | Ashley | `Ashley-@lab.LabInstance.Id` |
    | Robin | `Robin-@lab.LabInstance.Id` |
    | Ryan | `Ryan-@lab.LabInstance.Id` |

	!IMAGE[r56npfau.png](instructions348376/r56npfau.png)

1. [] On the menu bar at the top of the section, select **Run all** to execute all four cells.

    !IMAGE[3zlx1i5h.png](instructions348376/3zlx1i5h.png)
 
1. [] Wait for the execution to complete successfully.

    >[!Note] All cells have **completed** execution once the final cell displays a green check mark. This process may take a **couple of minutes**.

    !IMAGE[jkda78zp.png](instructions348376/jkda78zp.png)

1. [] Navigate to the **Lakehouse** that was created earlier and verify that the data is successfully loaded (it should be open in another tab).

    !IMAGE[LakehouseData](instructions348376/LHnavigation.png) 

1. [] Go to the **Tables** section and select the three dots (⋯), then select **Refresh** to load all tables under **dbo** schema.

    !IMAGE[LakehouseData](instructions348376/tablerefresh.png) 

1. [] Verify that tables are created automatically.
    
    !IMAGE[LakehouseTables.png](instructions367075/LakehouseTables.png)

1. [] Click on the **orders** table and observe that the **username** column has been populated with the **usernames** that you added to the notebook before execution.
    !IMAGE[Table order.png](instructions348376/Table order.png)

### Task 1.5: Create a data agent with the Lakehouse as the data source

In this task, a **Data Agent** will be created in Fabric workspace and linked with the **Lakehouse** data source.

1. [] Navigate to your **Fabric workspace**.

1. [] In your Fabric workspace, select the **New item** button in the top command bar.

1. [] In the **New item** creation pane, in the search bar, enter `Data Agent`.

1. [] Select the **Data Agent** card in the search results and select it to initiate creation.

     !IMAGE[DAnavigation](instructions344992/DAnavigation.png)

1. [] In the **Input a data agent name** field, enter `Order_Coverage_@lab.LabInstance.Id`, and select **Create**.

     !IMAGE[DataAgent.png](instructions367075/DataAgent.png)

    > [!Note] If any message appears, please select **Skip for now**.

    !IMAGE[popup2.png](instructions345319/popup2.png)

1. [] Once the data agent opens, navigate to the **Data** tab in the Explorer pane, select **Add Data**, and select **Data source**.

    !IMAGE[DataSource.png](instructions367075/DataSource.png)

1. [] Select the **Retail_Lakehouse_@lab.LabInstance.Id** Lakehouse, then select **Add** and verify that the Lakehouse is successfully attached.

    !IMAGE[FoundryDataAgentLakehouse](instructions344992/FoundryDataAgentLakehouse.png)

1. [] Expand **Retail_Lakehouse → schemas → dbo → Tables** and select all tables (carriers, customers, demand_signals, forecasts, inventories, order_lines, orders, product_categories, products, promotions, regions, returns, shipments, stores, warehouses).

     !IMAGE[FoundryDataAgentLakehouse](instructions344992/LHselection.png)

	> If you are unable to see **tables** after adding the **Lakehouse**, **remove** the Lakehouse from the **data source** and add it again. 

	>[!Note] Ensure all the above tables are selected to enable complete analytical coverage for the Retail data agent.

### Task 1.6: Add instructions, publish and validate the data agent

1. [] Click on **Agent instructions** from the **top menu**.

     !IMAGE[Agent inst.png](instructions348376/Agent inst.png)

1. [] In the **Agent instructions** section, remove any existing default content present in the instruction box, and enter instructions to provide guidance to control how the agent responds. 

1. [] Copy the following instructions and replace any existing text with them in the **Agent instructions** section:

     
     ```
    # Role
    You are Order Coverage, a read-only data agent for Zava store 214. You answer questions about customer orders assigned to sales representatives, for a store manager who is reassigning work. You never insert, update or delete data.

    # Data
    Use the orders table in the dbo schema of Retail_Lakehouse_@lab.LabInstance.Id.
    - Sales representative: username. Values: Ashley-@lab.LabInstance.Id, Robin-@lab.LabInstance.Id, Ryan-@lab.LabInstance.Id.
    - Order ID: ord_id
    - Order date: ord_dt
    - Order status: ord_status
    - Order amount: ord_total_amt
    - Payment method: paym_method_type
    Use other tables only when a question asks for customer or product details.

    # Interpreting questions
    - A first name such as "Robin" means the username that starts with "Robin-". If no username matches, say so.
    - Compare status values without regard to case. "Processing orders" means status = Processing. "Not in Processing" means every other status, including empty status.
    - "Orders that still need coverage" means the representative's orders minus any group the question says is already covered. If the question doesn't say what's covered, return all of the representative's orders and say that no exclusion was applied.
    - "Impact of <name> on leave" means all of that representative's orders, with no filters.
    - Apply every filter in the question. Don't add filters it doesn't ask for, such as date filters.

    # Response style
    Your answers are read by people, so make every answer clear, concise and human readable.
    - Start with one plain sentence that answers the question, for example: "Robin has <count> orders that aren't in Processing status, totaling <total>."
    - Then give the details as short labeled lines:
    Filter applied: <plain-language description>
    Order count: <number>
    Total order amount: <currency, two decimals, for example $1,234.56>
    Order IDs: <all IDs in ascending order, separated by commas. Never truncate the list.>
    - If the order count is more than 20, end with: "More than 20 orders are affected."
    - For a status breakdown, use a small table with the headers Status, Orders and Total amount.
    - Use plain business words, such as "order amount" and "status". Never show column names, SQL, code formatting, JSON or file attachments unless the user asks for them.
    - Refer to people by first name (Robin), not by username.
    - Never estimate. If a query fails or returns no rows, say so in one sentence.
    - Always include the full set of labeled lines, even for short questions and follow-ups. Never answer with the count alone.
    ```

   
1. [] After entering the instructions, select **Publish** to save the configuration.

    !IMAGE[agentpublish](instructions348376/agentpublish.png)

1. [] In the pop-up window, enter the following description, and then select **Publish**.

    ```
    Order Coverage. Read-only Zava store orders: which orders a sales representative (username) owns, which orders still need coverage, order IDs, order status, order counts and total order amount.
    ```

    >[!Note] Copilot Studio can only use a published data agent, and it uses this description to decide when to call it.

   !IMAGE[Publish Dagent.png](instructions348376/Publish Dagent.png)

1. [] After adding the instructions, select the **close (✕)** icon on the **Agent instructions** tab to exit the window.

     !IMAGE[agentclosing](instructions348376/agentclosing.png)

1. [] Once closed, the main Data Agent interface will be displayed, where you can start querying the agent using natural language.

1. [] In the query input area, ask questions using natural language, for example:
    ````
       How many orders are assigned to Ashley-@lab.LabInstance.Id and what is the total order amount?
    ````
1. [] Submit the query and review the response generated by the Data Agent.

1. [] Observe how the agent:
   - Interprets the question.  
   - Queries the underlying data using the ontology.  
   - Provides insights in a readable format.  

1. [] Try multiple queries and refine your questions to explore additional insights:

    `
    How many orders are assigned to Ryan-@lab.LabInstance.Id and what is the total order amount?
    `

    `
    How many orders are assigned to Robin-@lab.LabInstance.Id and what is the total order amount?
	`

    > **Note:**  
    > - Clear and specific questions provide more accurate results.  
    > - Responses may vary depending on how the question is framed.  
    > - The Data Agent uses the ontology to translate natural language into meaningful queries.

1. [] Ask the following question and **write down the order count and total order amount** in the response. You'll compare these values with the Handoff agent's answer in Exercise 4.

    ```
    How many of Robin-@lab.LabInstance.Id's orders are not in Processing status? List the order IDs and the total order amount.
    ```


### What we learned

- How to build a Lakehouse and load order data into it with a notebook.
- How to create a Fabric data agent, give it instructions and publish it for use in Copilot Studio.


===
# Exercise 2: Build the Handoff agent in Copilot Studio

In this exercise, you create the **Handoff** agent in Copilot Studio, add the Microsoft 365 tools it needs and connect the Order Coverage data agent. Ashley builds the agent before her busy day starts, so it's ready when her meetings run back to back.

## Outcome

- The Handoff agent is configured with Microsoft 365 tools
- Order Coverage is connected to Handoff and answers an order question

### Task 2.1: Create the Handoff agent

1. [] In Microsoft Edge, where Ashley is signed in, open a new tab and connect to `https://copilotstudio.microsoft.com`

1. [] If prompted for credentials, sign in as Ashley with `@lab.CloudPortalCredential(Ashley).Username` and the TAP `@lab.CloudPortalCredential(Ashley).AccessToken`.

1. [] In the bottom left, open the context menu (...) next to Ashely and select **Open classic experience**

	!IMAGE[OpenClassicExperience.png](instructions367075/OpenClassicExperience.png)

1. [] Close and skip any **Welcome** messages that appear.

1. [] On the left pane, select **Agents**, and then **Create a blank agent**.

	!IMAGE[BlankAgent.png](instructions367075/BlankAgent.png)

1. [] In the **Name your agent** field, enter `Handoff`.

	!IMAGE[HandoffAgent.png](instructions367075/HandoffAgent.png)

1. [] Select **Edit** in **Details** and in the **Description** field, enter the following:

	!IMAGE[Details.png](instructions367075/Details.png)

    ```
    Helps Ashley find what still needs her attention between meetings and hand off work without assigning the same work twice.
    ```

1. [] Select **Save**.

	!IMAGE[5uhoam8r.png](instructions367075/5uhoam8r.png)

1. [] Navigate to **Instructions** and select **Edit**.

	!IMAGE[EditInstructions.png](instructions367075/EditInstructions.png)

1. [] In the **Instructions** field, paste the following instructions:

    ```
    # Handoff

    ## Role
    You help Ashley, the store manager of Zava store 214, find what still needs her attention between meetings and hand off work without assigning the same work twice.

    # Time zone
    Show every date and time in Ashley's own time zone, never in UTC. Work out her time zone before your first answer that includes a time, and reuse it for the rest of the conversation.

    How to find Ashley's time zone:
    1. Use the Calendar tool to list today's events on Ashley's calendar.
    2. Pick an event that Ashley organized, preferably "Store 214 morning huddle". Get that event and select originalStartTimeZone and originalEndTimeZone.
    3. Use the originalStartTimeZone value, for example "Pacific Standard Time", as Ashley's time zone.
    4. If no event Ashley organized is available, or the value is empty, "UTC" or "tzone://Microsoft/Custom", use Pacific Standard Time and say once: "Times are shown in Pacific time."

    How to use it:
    - The Mail, Calendar and Teams tools return times in UTC. Convert every time to Ashley's time zone before you show it, including daylight saving time when it applies.
    - Never show a UTC time or a time with a "Z" or "+00:00" suffix.
    - Show times in 12-hour format with the short zone name, for example "2:00 PM PST". Show dates as weekday, month and day, for example "Tuesday, December 15".
    - Treat any time that Ashley or Ryan writes, such as "2 PM" or "this afternoon", as Ashley's time zone.
    - When you create or update a calendar event, set the start and end timeZone to Ashley's time zone, using the same name, for example "Pacific Standard Time". Never send UTC times to the Calendar tool.
    - Use Ashley's time zone for any time you write in a Teams message, email or event description.
    - Decide what "today", "this afternoon" and "tomorrow" mean from the current date in Ashley's time zone.

    ## Sources
    - Calendar: Ashley's meetings, including the notes in the description of the "Store 214 morning huddle" event, and the availability of her team.
    - Teams: Ashley's chats with her team.
    - Mail: Ashley's Outlook email.
    - User profile: Ashley's direct reports.
    - Word: create documents in Ashley's OneDrive.
    - Order Coverage (connected Fabric data agent, when available): read-only answers about orders. Use it for any question about orders, order IDs, counts or order amounts. Don't use it for questions about meetings, notes or chats.

    ## Commitments
    - Read the latest "Store 214 morning huddle" notes for action items and owners.
    - Before you propose any assignment, check Teams chats and email from Ashley's team for commitments people already made, and quote them. Never assign work that someone already committed to.

    ## Proposing a handoff
    Show a proposal and wait. Include:
    1. The orders that still need coverage: order IDs, order count and total order amount from Order Coverage.
    2. The proposed assignee and a free time slot from their calendar.
    3. The exact Teams message you will send.
    4. The calendar invitation you will create (title, time, attendees).
    5. The exact text you will add to the huddle notes.
    Do not send, create or update anything until Ashley explicitly approves, for example "Approve" or "Send it".

    ## Zava approval rule
    If a handoff affects more than 20 orders, start the proposal with "Approval required: more than 20 orders are affected." If 20 or fewer orders are affected, say that approval isn't required, but still wait for Ashley to confirm.

    ## After approval
    - Before you send, check Teams and Calendar for a handoff message or invitation for the same orders today. If one exists, don't create another one. Report the existing one instead.
    - Send one Teams chat message to the assignee and create one calendar invitation.
    - Update the "Store 214 morning huddle" event: keep the existing description and append "Coverage update: <assignee> asked to cover <count> orders (<order IDs>). Approved by Ashley on <date>. Acceptance pending."

    ## Status checks
    When Ashley asks what still needs her attention, report: what each person accepted, what was sent (message and invitation, with times), and whose replies are still pending.

    ## Documenting the procedure
    When asked to document the process, use Word to create a document in Ashley's OneDrive named "Order Coverage Procedure - <YYYY-MM-DD>" with these sections:
    1. Objective
    2. When to use
    3. Step-by-step
    4. Approval rule: if more than 20 orders are affected, the store manager must approve before anything is sent. If 20 or fewer, the orders can be assigned after confirmation.
    5. Notification template (Subject, To, Content)
    6. Tracking responses
    Use only what happened in this conversation. Reply with the document link.

    # Response style
    Ashley reads your replies between meetings. Every reply must be clear, concise and easy to read.
    - Lead with the answer in one or two plain sentences, then the details.
    - Use short headings and bullets. No paragraph longer than three sentences.
    - Use plain business language: "order amount", not ord_total_amt. Never show column names, code, SQL, JSON, file attachments or raw tool output.
    - Rewrite Order Coverage results in your own words, but keep the order IDs, count and total exactly as returned.
    - Write amounts as currency with two decimals, for example $1,234.56. Write dates and times in full, for example "Thursday, December 10, 2:00 PM", in Ashley's time zone.
    - List order IDs on one line, separated by commas.
    - Use names (Ryan, Robin), never usernames or email addresses, unless Ashley asks.

    # Guardrails
    - Every fact must come from a tool or Order Coverage. If something isn't found, say so. Never fabricate names, order IDs, amounts, dates or times.
    - Send, create and update actions happen only after explicit approval, and only once.
    - Don't show internal IDs.
    ```

1. [] Select **Save**.

	!IMAGE[InstructionSave.png](instructions367075/InstructionSave.png)


#### Add the Microsoft 365 tools

1. [] Navigate to the **Tools** tab and select **Add a tool**.

	!IMAGE[Tools.png](instructions367075/Tools.png)

1. [] In the **Add tool** dialog, in the filter row, select **Model Context Protocol**.

	!IMAGE[MCP.png](instructions367075/MCP.png)

    >[!Note] Don't select the **Add new MCP** card. It's for connecting a custom server by URL.

1. [] In the search box, enter `mail`, and then select **Mail (Preview)**. Its subtitle is **Mail MCP**.

	!IMAGE[MailMCP.png](instructions367075/MailMCP.png)

    >[!Note] Don't select **Email Management MCP Server**. Select the tool whose subtitle ends in **MCP**.

1. [] Under **Connections**, select the dropdown and select **Create new connection**.

	!IMAGE[CreateNewConnection.png](instructions367075/CreateNewConnection.png)

1. [] leave the defaults, **Authentication type** should be set to **Login with Microsoft Entra ID**, and select **Create**.

	!IMAGE[CreateConnection.png](instructions367075/CreateConnection.png)

1. [] In the **Pick an account** window, select **Ashley's** account.

1. [] Select **Add and configured**.

	!IMAGE[AddandConfigure.png](instructions367075/AddandConfigure.png)

1. [] Repeat the previous steps to add the following tools and **Create new connection** for each tool:

    | Search for | Select | Handoff uses it to |
    | -------- | -------- | -------- |
    | `calendar` | **Calendar (Preview)** | Read the huddle notes, check Ryan's availability, send the invitation and update the huddle notes |
    | `teams` | **Teams (Preview)** | Read Ryan's message and send the handoff message |
    | `word` | **Word (Preview)** | Create the coverage procedure document |

1. [] Confirm that **Mail**, **Calendar**, **Teams** and **Word** appear on the **Tools** tab and they are all **Enabled**.

	!IMAGE[EnabledTools.png](instructions367075/EnabledTools.png)

### Task 2.2: Connect Order Coverage to Handoff

1. [] Select the **Agents** tab at the top of the **Handoff** agent, and then select **Add** under **Add an agent**.

	!IMAGE[AddanAgent.png](instructions367075/AddanAgent.png)

1. [] Select **Connect to an external agent** and select **Microsoft Fabric**.

	!IMAGE[FabricConnection.png](instructions367075/FabricConnection.png)

1. [] Under **connection** select the dropdown and select **Create new connection**. 

	!IMAGE[CreateFabricConnection.png](instructions367075/CreateFabricConnection.png)

1. [] Select **Create**.

	!IMAGE[CreatedataAgent.png](instructions367075/CreatedataAgent.png)

1. [] In the **Pick an account** screen, select Ashley's account. 

1. [] Select **Next**

	!IMAGE[Next.png](instructions367075/Next.png)

1. [] In the **Select agent to connect** screen, select **Order_Coverage_@lab.LabInstance.Id** and select **Next**.

	!IMAGE[SelectAgents.png](instructions367075/SelectAgents.png)

1. [] Replace the description with the following:

    ```
    Read-only. Use for any question about Zava store orders: which orders a sales representative owns, which orders still need coverage, order IDs, order counts and total order amount. Do not use for meetings, notes, chats or email.
    ```

1. [] Select **Add and configure**.

	!IMAGE[AddandConfigure1.png](instructions367075/AddandConfigure1.png)

1. [] Confirm that **Order_Coverage_@lab.LabInstance.Id** appears on the **Agents** tab and **Enabled**.

	!IMAGE[EnabledAgent.png](instructions367075/EnabledAgent.png)

### Task 2.3: Test the connection to Order Coverage

1. [] In the upper-right corner, select **Start new test session** to open a new test pane.

	!IMAGE[TestAgent.png](instructions367075/TestAgent.png)

1. [] Enter the following question:

    ```
    How many of Robin-@lab.LabInstance.Id's orders are not in Processing status?
    ```

    >[!Note] If you're asked to connect to Microsoft Fabric or allow a tool, follow the prompts and sign in as Ashley, and then enter the prompt again.
    > !IMAGE[Allow.png](instructions367075/Allow.png)

1. [] On the left hand side, take a look at the flow and verify that Handoff calls **Order Coverage**.

	!IMAGE[OrderCoverage.png](instructions367075/OrderCoverage.png)

1. [] Verify that the **order count** and **total order** amount match the answer for Robin from the Fabric data agent in Task 1.6 in the response.

### What we learned

- How to create a Copilot Studio agent and add Microsoft 365 tools for Mail, Calendar, Teams and Word.
- How to give an agent only the tools the scenario needs.
- How to connect a Fabric data agent to a Copilot Studio agent as a read-only connected agent.


===
# Exercise 3: Simulate Ashley's morning

With the agents built, Ashley's day begins. In this exercise, you recreate her morning: the huddle notes, the regional managers' call she's about to join, Robin's sick leave and Ryan's offer in Teams. These are the Microsoft 365 signals Handoff reads in the next exercise.

## Outcome

- The huddle and the regional managers' call are on Ashley's calendar
- Robin's out-of-office reply, Teams message and email exist
- Ryan's commitment is posted in Teams and blocked on his calendar

### Task 3.1: Record the morning huddle as Ashley

1. [] In Microsoft Edge, open a new tab and connect to `https://outlook.office.com/calendar`

1. [] If prompted, sign in by using the following information:

    | Object | Value |
    | -------- | -------- |
    | Email | `@lab.CloudPortalCredential(Ashley).Username` |
    | TAP | `@lab.CloudPortalCredential(Ashley).AccessToken` |

1. [] If prompted with "Stay signed in?" select **Yes** and proceed.

1. [] Select **New event** and enter the following details:

	!IMAGE[NewEvent1.png](instructions367075/NewEvent1.png)

    | Field | Value |
    | -------- | -------- |
    | Title | `Store 214 morning huddle` |
    | Attendees | `@lab.CloudPortalCredential(Ryan).Username` and `@lab.CloudPortalCredential(Robin).Username` |
    | Start | Today, one hour before the current time |
    | Duration | 30 minutes |

1. [] In the event description, paste the following huddle notes:

    ```text
    Store 214 morning huddle - notes

    Robin is out sick today and tomorrow. Her open customer orders still need owners.
    Holiday endcap reset moves to Thursday.

    Action items
    1. Ashley - Arrange coverage for Robin's open orders and confirm owners with the team. (Open)
    2. Ryan - Cover Robin's morning orders (confirming in Teams). (Open)
    3. Ashley - Send the weekend staffing plan to the regional manager by Friday. (Open)
    ```

1. [] Select **Send**.

	!IMAGE[SendEmail.png](instructions367075/SendEmail.png)

1. [] Select **New event** again and create the meeting Ashley is about to join:

    | Field | Value |
    | -------- | -------- |
    | Title | `Regional managers' call` |
    | Start | Today, at the next half hour |
    | Duration | 1 hour |

1. [] Select **Save**.


### Task 3.2: Simulate Robin's sick leave

>[!Note] These steps create the signals the Handoff agent reads with its Microsoft 365 tools: Robin's out-of-office reply, Teams message and email.

1. [] In Microsoft Edge, Select the ellipsis **(...)** in the upper-right corner, and then select **New InPrivate window**.

	!IMAGE[pvwh8v48.png](instructions348376/pvwh8v48.png)

1. [] In the new browser, connect to `https://teams.microsoft.com`

1. [] Sign in as Robin by using the following:

    | Object | Value |
    | -------- | -------- |
    | Email | `@lab.CloudPortalCredential(Robin).Username` |
    | TAP | `@lab.CloudPortalCredential(Robin).AccessToken` |

    >[!Note] You can safely close any pop-up windows that appear.

1. [] In the upper-right corner, select your **user profile**, and then select **Set status message**.

    !IMAGE[vdo8ci3s.png](instructions348376/vdo8ci3s.png)

1. [] At the bottom of the status message panel, select **Schedule out of office**.

    !IMAGE[s1etc6tt.png](instructions348376/s1etc6tt.png)

1. [] Switch on the **Turn on automatic replies** toggle, then paste the following message into the **Out of office message** text box and select **Save**:

    ```text
    I'll be taking sick leave for 2 days.
    ```

    !IMAGE[et2b719q.png](instructions348376/et2b719q.png)

1. [] Back on the upper-right corner, select your user profile again, select the **Available** status, and then choose **Appear offline**.

    !IMAGE[pzqsxsvj.png](instructions348376/pzqsxsvj.png)

1. [] On the left menu, select **Chat**.

	!IMAGE[6uzamvr0.png](instructions348376/6uzamvr0.png)

1. [] In the search bar at the top of the screen, search for `@lab.CloudPortalCredential(Ashley).Username`, and then select **Ashley**.

	!IMAGE[AshleyUser.png](instructions367075/AshleyUser.png)

1. [] Send the following message:

    ```text
    Hi Ashley, I will be on sick leave for the next 2 days.
    ```

    !IMAGE[um2om0q1.png](instructions348376/um2om0q1.png)

1. [] In the upper left, select the **app launcher** (9 dots), and then select **Outlook**.
     !IMAGE[teams.png](instructions348376/teams.png)

1. [] In Outlook, select **New mail**, and compose an email with the following details:

	!IMAGE[NewMail.png](instructions367075/NewMail.png)
   
    - **To:** `@lab.CloudPortalCredential(Ashley).Username`
    - **Subject:** `Sick Leave for 2 Days`
    - **Body:**

        ```text
        Hi Ashley,
        I will be on sick leave for the next 2 days due to health reasons.

        Thanks for your understanding.
        ```

1. [] Select  **Send**.

    !IMAGE[mcpaof4r.png](instructions348376/mcpaof4r.png)

1. [] Once the Teams status, chat message, and email have been sent, close the InPrivate window.

### Task 3.3: Post Ryan's commitment in Teams

1. [] In Microsoft Edge, select the ellipsis **(...)** in the upper-right corner, and then select **New InPrivate window**.

	!IMAGE[pvwh8v48.png](instructions348376/pvwh8v48.png)

1. [] In the new browser, connect to `https://teams.microsoft.com`

1. [] Sign in as Ryan by using the following:

    | Object | Value |
    | -------- | -------- |
    | Email | `@lab.CloudPortalCredential(Ryan).Username` |
    | TAP | `@lab.CloudPortalCredential(Ryan).AccessToken` |

    >[!Note] You can safely close any pop-up windows that appear.

1. [] On the left menu, select **Chat**.

1. [] In the search bar at the top of the screen, search for `@lab.CloudPortalCredential(Ashley).Username`, and then select **Ashley**.

1. [] Send the following message:

    ```text
    Hi Ashley, I saw Robin is out. I'll take Robin's morning orders - the ones already in Processing status. If anything is left, send me the list and a proposed time so I can confirm.
    ```

1. [] In the upper left, select the **app launcher** (9 dots), and then select **Outlook**. Select **Calendar**.

1. [] Select **New event**, enter the following details, and then select **Save**:

	!IMAGE[RyanEvent.png](instructions367075/RyanEvent.png)

    | Field | Value |
    | -------- | -------- |
    | Title | `Morning orders (covering Robin)` |
    | Start | Today, at the current time |
    | Duration | 3 hours |
    | Show as | Busy |

1. [] Close the InPrivate window.


### What we learned

- How the huddle notes, out-of-office reply, Teams messages, email and calendar events become the work context an agent reads.
- How an existing commitment, such as Ryan's offer, is recorded in Microsoft 365 before anyone assigns work.


===
# Exercise 4: Ask Handoff what still needs Ashley's attention

Ashley is between meetings. In this exercise, she asks Handoff what she agreed to do, who has already committed to help and which of Robin's orders still need coverage. Handoff then proposes the remaining handoff.

## Outcome

- Ashley's commitment and Ryan's existing commitment are verified
- Outstanding order IDs and their total amount are verified against Fabric
- The proposed handoff is reviewed

### Task 4.1: Ask what still needs Ashley's attention

1. [] Return to the **Copilot Studio** tab and open the **Handoff** agent. If the test pane isn't open, in the upper-right corner, select **New test session**.

1. [] Enter the following prompt:

    ```
    My next meeting is starting. What still needs my attention?
    ```

    >[!Note] If you're asked to connect or allow a tool, follow the prompts and sign in as Ashley, and then enter the prompt again.

1. [] Verify that the response mentions the **Regional managers' call**, Robin's absence and the coverage action item from the huddle.

	>[!Note] The response can take several minutes to complete.

1. [] Enter the following prompt:

    ```
    What did I agree to do in this morning's huddle?
    ```

1. [] Verify that the response lists **Arrange coverage for Robin's open orders** as Ashley's action item.

1. [] Enter the following prompt:

    ```
    Has anyone already committed to covering any of Robin's work? Quote the message.
    ```

1. [] Verify that the response quotes Ryan's Teams message and states that Ryan is covering Robin's **morning orders in Processing status** only.

### Task 4.2: Compare a huddle question with an order-coverage request

1. [] In the test pane, start a **New test session**.

1. [] Enter the following huddle-only question:

    ```
    Who owns each action item from this morning's huddle?
    ```

1. [] Verify that Handoff answers from the huddle notes and does **not** call Order Coverage.

1. [] Enter the following order-coverage request:

    ```
    Ryan already took Robin's morning orders in Processing status. Which of Robin's orders still need coverage? Give me the order IDs, the count and the total order amount.
    ```

    >[!Note] If you're asked to connect to Microsoft Fabric, follow the prompts and sign in as Ashley.

1. [] Verify that Handoff calls **Order Coverage**, and that the order IDs, count and total order amount match the values you wrote down in Task 1.6.

1. [] Verify that the response states that **more than 20 orders are affected**.

### Task 4.3: Review the proposed handoff

1. [] In the **Handoff** test pane, enter the following prompt:

    ```
    Propose a handoff of the orders that still need coverage to Ryan. Check his availability first.
    ```

1. [] Review the proposal and verify that it includes:

    - **Approval required: more than 20 orders are affected.**
    - The same order IDs, count and total order amount as Task 4.2
    - A time slot that doesn't overlap **Morning orders (covering Robin)** on Ryan's calendar
    - The exact Teams message, calendar invitation and huddle notes update

1. [] Verify that the proposal doesn't include Robin's morning orders in Processing status. Ryan already committed to those.

    >[!Alert] If the proposal includes the morning orders, reply `Remove the morning orders Ryan already committed to and show the proposal again.`

### What we learned

- How an agent combines meeting notes, Teams messages and email to recover commitments.
- How an agent delegates order questions to a connected agent, and answers meeting questions itself.
- How Handoff combines Microsoft 365 context and Order Coverage results into one proposal.


===
# Exercise 5: Approve and send the remaining handoff

In this exercise, Ashley approves the proposed handoff. Handoff sends the Teams message, creates the calendar invitation and updates the huddle notes, and you verify the results.

## Outcome

- Proposed handoff approved by Ashley
- Teams message sent and calendar invitation created
- Huddle action item updated

### Task 5.1: Approve and send the handoff

1. [] Enter the following prompt:

    ```
    Approve. Send it.
    ```

    >[!Alert] You may be asked to confirm or allow the Teams and Calendar tools to send a message, create an event or update an event. Confirm each time.

1. [] Verify that the response confirms the Teams message, the calendar invitation and the huddle notes update.

### Task 5.2: Verify the handoff in Microsoft 365

1. [] Open a new browser tab and connect to `https://teams.microsoft.com`. 

1. [] Select **Chat**, and then open the chat with **Ryan**. 

1. [] Verify that the handoff message appears below Ryan's earlier message.

	!IMAGE[RyanMessage.png](instructions367075/RyanMessage.png)

1. [] Open a new browser tab and connect to `https://outlook.office.com/calendar`. 

1. [] Verify that the coverage invitation with Ryan appears on Ashley's calendar.

	!IMAGE[HandoffEvent.png](instructions367075/HandoffEvent.png)

1. [] Open the **Store 214 morning huddle** event. 

1. [] Verify that the description ends with the **Coverage update** line, including **Approved by Ashley** and **Acceptance pending**.

	!IMAGE[CoverageUpdate.png](instructions367075/CoverageUpdate.png)

### What we learned

- How an approval rule keeps Ashley in control before anything is sent.
- How to verify the agent's actions in Teams and Outlook.


===
# Exercise 6: Check what is still pending and document the process

After her second meeting, Ashley checks what Ryan accepted, what was sent and whose reply is still pending. She then records the coverage procedure in Word.

## Outcome

- Ryan's response confirmed as pending
- No duplicate message or invitation created
- Coverage procedure saved in Word with Zava's approval rule

### Task 6.1: Repeat Ashley's request

1. [] Return to the **Copilot Studio** tab. In the **Handoff** test pane, enter the following prompt:

    ```
    My next meeting has started. What still needs my attention?
    ```

1. [] Verify that the response reports that the handoff to Ryan was sent and that **Ryan's response is still pending**.

1. [] Enter the following prompt:

    ```
    Make sure Ryan has the handoff for Robin's remaining orders.
    ```

1. [] Verify that Handoff reports the existing message and invitation, and doesn't send new ones.

1. [] In Teams and Outlook, verify that there is still **only one** handoff message to Ryan and **only one** coverage invitation.

### Task 6.2: Document the coverage procedure in Word

1. [] In the **Handoff** test pane, enter the following prompt:

    ```
    Document the order coverage procedure we just followed in Word. Include Zava's approval rule: if more than 20 orders are affected, approval is required; if 20 or fewer orders are affected, the orders can be assigned after confirmation. Do not add any specific dates, order numbers, or amount figures as this document will be for reference.
    ```

    >[!Note] Confirm if you're asked to allow the Word tool to create a document.

1. [] Select the **link** in the response to open the **Order Coverage Procedure** Word document.

	!IMAGE[WordLink.png](instructions367075/WordLink.png)

1. [] Verify that the document includes the approval rule for **more than 20 affected orders**, and that it's saved in Ashley's **OneDrive**.

### What we learned

- How the agent reports what was sent and whose replies are still pending.
- How instructions prevent duplicate messages and invitations when a request is repeated.
- How to turn a completed handoff into a documented procedure in Word.

### Conclusion

You've configured a **Handoff** agent in Copilot Studio with **Microsoft 365 tools**, connected a read-only **Order Coverage** data agent over **Microsoft Fabric** data, and used them to recover commitments, avoid duplicate assignments, hand off the remaining orders with Ashley's approval, and document the process.

===

### Resources

Use the following Microsoft documentation to learn more about the features used in this lab.

#### Microsoft Fabric

| Topic | Link |
| -------- | -------- |
| Create a workspace | [Create a workspace](https://learn.microsoft.com/en-us/fabric/fundamentals/create-workspaces) |
| Create a lakehouse | [Create a lakehouse in Microsoft Fabric](https://learn.microsoft.com/en-us/fabric/data-engineering/create-lakehouse) |
| Import and run notebooks | [How to use Microsoft Fabric notebooks](https://learn.microsoft.com/en-us/fabric/data-engineering/how-to-use-notebook) |
| Create a data agent | [Create a Fabric data agent](https://learn.microsoft.com/en-us/fabric/data-science/how-to-create-data-agent) |
| Write data agent instructions | [Configure your data agent](https://learn.microsoft.com/en-us/fabric/data-science/data-agent-configurations) |
| Improve data agent answers | [Best practices for improving data agent query generation](https://learn.microsoft.com/en-us/fabric/data-science/data-agent-configuration-best-practices) |
| End-to-end data agent example | [Fabric data agent example with the AdventureWorks dataset](https://learn.microsoft.com/en-us/fabric/data-science/data-agent-end-to-end-tutorial) |

#### Microsoft Copilot Studio

| Topic | Link |
| -------- | -------- |
| Create an agent (classic experience) | [Quickstart: Create and deploy an agent with the standard harness](https://learn.microsoft.com/en-us/microsoft-copilot-studio/fundamentals-get-started) |
| Write agent instructions | [Write agent instructions](https://learn.microsoft.com/en-us/microsoft-copilot-studio/authoring-instructions) |
| Microsoft 365 tools | [Copilot reference (preview)](https://learn.microsoft.com/en-us/microsoft-copilot-studio/mcp-copilot-tools) |
| Mail tool | [Mail reference (preview)](https://learn.microsoft.com/en-us/microsoft-copilot-studio/mcp-mail-tools) |
| Model Context Protocol tools | [Connect your agent to an existing Model Context Protocol (MCP) server](https://learn.microsoft.com/en-us/microsoft-copilot-studio/mcp-add-existing-server-to-agent) |
| Connect a Fabric data agent | [Connect to a Microsoft Fabric Data agent (preview)](https://learn.microsoft.com/en-us/microsoft-copilot-studio/add-agent-fabric-data-agent) |
| Test an agent | [Test your agent](https://learn.microsoft.com/en-us/microsoft-copilot-studio/authoring-test-bot) |

===

>[!Alert] **IMPORTANT:** These labs are hosted on the Skillable platform. Completion data is collected and then exported to Success Factors every Monday. SF require another 7-10 days to process that data. The status for this lab will be visible in Viva and Learning Path next week. 
>
Be sure to select "**Submit**" in the bottom right corner to get credit for completing this lab. 

@lab.ActivityGroup(completionsurvey)

>[!Alert] After answering the survey questions, select **submit** to complete and end the lab. **This is required in order to receive credit for lab completion**.