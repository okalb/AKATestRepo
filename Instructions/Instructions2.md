# Build an AI-Ready Secure Foundation with Zero Trust

Secure AI adoption depends on a strong security foundation across your organization. Zero Trust helps you strengthen that foundation by verifying access, limiting permissions, and preparing for threats.

Use the <[Microsoft Zero Trust Workshop and Assessment](https://microsoft.github.io/zerotrustassessment/) to turn security findings into a practical action plan. The Assessment helps you understand your current security posture. The Workshop provides deployment guidance and organizes improvements into **First**, **Then**, and **Next**.

### Lab overview

- Start with sample Assessment results to identify priorities for your Zero Trust roadmap. 
- Use the Workshop guidance to plan improvements and practice selected configuration steps in your lab tenant.
- Record your findings and next steps in the Workshop, then use its Progress Report to review your action plan.

This lab prepares policies for future testing and rollout. It does not enforce access controls or deploy updates.

### Before you begin

You need access to Entra Conditional Access and Intune, with permission to create groups and policies. The user-risk policy requires Microsoft Entra ID P2.

1. Sign in to your lab VM using the following credentials:

	**Username**: +++@lab.VirtualMachine(Windows11).Username+++    
	**Password**: +++@lab.VirtualMachine(Windows11).Password+++

1. Open **Microsoft Edge** and go to +++https://zerotrust.microsoft.com/+++.

>[!note] Keep the Workshop open in the same browser profile throughout the lab so your notes are available in the final report.

===

## Section 1 - Zero Trust, the Assessment, and the Workshop

<[Zero Trust](https://learn.microsoft.com/en-us/security/zero-trust/zero-trust-overview) is a modern security approach based on a simple idea: **never trust, always verify**.

AI assistants and agents use identities and permissions to access organizational data. Before expanding AI use, understand your current security posture and prioritize the improvements needed to support secure adoption.

Zero Trust uses three principles:

| Principle |  |
|---|---|
| Verify explicitly | Evaluate identity, authentication, device posture, and other available signals before granting access. |
| Use least privilege access | Limit user and agent permissions, review unnecessary access, and identify accountable owners. |
| Assume breach | Limit what a compromised identity or device can reach, protect sensitive data, and monitor for threats. |

**Business enablement:** Apply these principles to support your organization's priorities and manage risk.

### Use the Assessment and Workshop together

The Workshop and Assessment help you **learn, plan, and assess**. Following the <[Zero Trust Workshop Plan](https://microsoft.github.io/zerotrustassessment/guide), start with Assessment results, then use Workshop tasks to prioritize improvements and build an action plan.

1. **Establish your baseline with the Assessment**
    - Open the prepared sample report in a new tab:
   +++https://microsoft.github.io/zerotrustassessment/demo/+++

    - Use the navigation menu at the top of the page to explore Assessment results by security pillar.
    
    	>[!note] For example, select **Identity** to review whether privileged accounts have registered phishing-resistant authentication methods. These are sample results, not a live report from your lab tenant.

    	!IMAGE[2po7p1o0.png](instructions367784/2po7p1o0.png)

1. **Prioritize improvements in the Workshop**  

	- The Workshop groups tasks into **First**, **Then**, and **Next** to help you build your Zero Trust roadmap.

    	!IMAGE[81ni0o2d.png](instructions367784/81ni0o2d.png)

    - Each task provides **View details** for deployment guidance, **Status** for tracking progress, **Notes** for your findings and next steps, and **Save** to store your changes.

    - In Section 2, you'll use these controls to record your Assessment observations and prioritize an improvement.

        >[!note] Portal changes don't update the Workshop automatically. Add your configuration results and any blockers to your existing notes as you continue.
        >
        !IMAGE[1isqw7ck.png](instructions367784/1isqw7ck.png)

1. **Build your action plan with the Progress Report**

   In Section 7 of this lab, you'll generate a summary of your Workshop progress. You'll use it alongside the Assessment results to review findings and prioritize next steps.

	>[!note] These examples are a starting point. In the next section's hands-on time, explore the Assessment results and Workshop guidance that interest you.
	>
    >!IMAGE[6ufrennu.png](instructions367784/6ufrennu.png)

===

## Section 2 - Review Assessment results and prioritize improvements

Review two sample results and decide which improvement you would address first. Save your observations about both in the matching Workshop task's **Notes**.

1. Return to the **Zero Trust Assessment** tab.

1. Select **Identity** at the top.

	!IMAGE[uxziqb7j.png](instructions367784/uxziqb7j.png)

1. Under **Assessment results**, search for +++Privileged accounts+++ and select **Privileged accounts have phishing-resistant methods registered**.

	!IMAGE[ymcqfjvz.png](instructions367784/ymcqfjvz.png)

    The sample reports **Failed**, indicating that some privileged accounts haven't registered phishing-resistant authentication methods. This result doesn't establish whether phishing-resistant authentication is required during sign-in.

    !IMAGE[ae20ne7a.png](instructions367784/ae20ne7a.png)

1. Review the finding's status, explanation, and supporting evidence. 

	>[!note] Consider what additional sign-in evidence is needed to verify authentication enforcement.

1. Select **Devices** at the top.

1. Under **Assessment results**, search for +++Update policies+++ and select **Update policies are enforced to reduce risk from unpatched vulnerabilities**. Open its details. 

	!IMAGE[1ust4ejp.png](instructions367784/1ust4ejp.png)

	>[!note] Sample product names may be obfuscated, such as **Suvexa 03261** before this title.

    This policy check **Passed**. Installation and restart results are still needed to check the 14-day objective.

    !IMAGE[bykelrtr.png](instructions367784/bykelrtr.png)

1. Review whether the evidence covers:
    - Policy configuration.
    - Policy assignment.
    - Update installation results.

1. Identify what's missing to check the **14-day patching objective**.

1. Decide which improvement you'd address first.

    >[!note] Consider affected accounts or devices, potential exposure, and evidence still needed.

1. Return to the **Zero Trust Workshop** tab.

1. Go to the task for that improvement:
    - **Identity** > **Rollout Conditional Access with Authentication Strength controls**, or
    - **Devices** > **Update rings**

	!IMAGE[jb37yely.png](instructions367784/jb37yely.png)
    or
    !IMAGE[rfmrw02n.png](instructions367784/rfmrw02n.png)

1. Select **View details** from the bottom pane.

	!IMAGE[lvwtnge2.png](instructions367784/lvwtnge2.png)

    - Review the guidance, then return to the **Zero Trust Workshop** tab.

1. Set **Status** to **In Planning** from the bottom pane.

1. In **Notes**, describe what both Assessment results show. You can also explain which improvement you'd address first and why, and what additional evidence you need.

1. Select **Save** to save your notes and task status.

>[!knowledge] **Explore further:** You can explore the Workshop's other pillars and guidance on your own before continuing to Section 3 of this lab.

===

## Section 3 - Identity: phishing-resistant authentication and risky or dormant access

A compromised account gives an attacker the access and permissions of that identity. AI tools and agents can make that access faster to exploit, including finding sensitive data or taking actions on the account's behalf.

Phishing-resistant MFA helps prevent takeover. A user-risk policy requires remediation when an account is likely compromised, while sign-in activity helps identify dormant accounts that retain unnecessary access.

The following exercise combines **Phishing-resistant MFA** with remediation for high-risk users, supporting the Workshop task **Rollout Conditional Access with Authentication Strength controls**. Keep the policy **Report-only** and scoped to the empty pilot group.

### Create a scoped report-only policy

References: <[Conditional Access with phishing-resistant MFA](https://learn.microsoft.com/en-us/entra/identity/conditional-access/policy-admin-phish-resistant-mfa) and <[Require remediation for risky users](https://learn.microsoft.com/en-us/entra/identity/conditional-access/policy-risk-based-user).

Use an **empty pilot security group** and **Report-only** mode to practice configuring the policy without affecting sign-ins.

1. In a separate browser tab, go to +++https://entra.microsoft.com/+++ and sign in with the following credentials:  

    >**Username:** +++@lab.CloudCredential(PromoCode).AdministrativeUsername+++  
    **Temporary Access Pass: +++@lab.Variable(TAP)+++**

1. Go to **Entra ID** > **Groups** > **All groups** and select **New group**.

1. Enter the following group settings:

    - **Group type:** Security
    - **Group name:** +++ZT-Lab-PhishingResistant-Pilot+++
    - **Membership type:** Assigned
    - **Members:** Leave empty
    - **Microsoft Entra roles can be assigned to the group:** **No**, if displayed

    !IMAGE[hq7btxy0.png](instructions367784/hq7btxy0.png)

1. Select **Create**.

1. Open the saved group. Confirm **Assigned** membership, **no members**, and no role assignment.

    !IMAGE[x8wh83n9.png](instructions367784/x8wh83n9.png)

1. Go to **Entra ID** > **Conditional Access** > **Policies** and select **New Policy**.

	!IMAGE[xv15w6rl.png](instructions367784/xv15w6rl.png)

1. Name the policy +++ZT-Lab-Require-Phishing-Resistant-MFA+++.  

1. Under **Assignments**, go to **Users, agents, or workload identities**.  
    - Under **What does this policy apply to?**, confirm **Users and groups** is selected.  
    - Under **Include**, select **Select users and groups** > **Users and groups**.
    - Under **Select**, open the group picker, search for and select +++ZT-Lab-PhishingResistant-Pilot+++.  
    - Select **Select** to confirm the picker.

        !IMAGE[w03z43rw.png](instructions367784/w03z43rw.png)

1. Go to **Target resources**.  
    - Under **Select what this policy applies to**, confirm **Resources (formerly cloud apps)** is selected.  
    - Under **Include**, select **All resources (formerly 'All cloud apps')**.

    	>[!note] **All resources** covers resources, not additional users. Only the pilot group should be included.

    	!IMAGE[69o2xr1b.png](instructions367784/69o2xr1b.png)

1. Go to **Conditions** > **User risk**.
	- Set **Configure** to **Yes**.
    - Set user risk level to **High** and select **Done**.

    	!IMAGE[jwnpkq80.png](instructions367784/jwnpkq80.png)
    
1. Under **Access controls**, go to **Grant**.  
	- Select **Grant access**.  
	- Select **Require risk remediation**.

    	>[!note] **Require authentication strength** is selected automatically.

	- Under **Require authentication strength**, choose **Phishing-resistant MFA**.  
	- Select **Select** to save the settings.  

		!IMAGE[8ym2om4s.png](instructions367784/8ym2om4s.png)

    	>[!note] Under **Session**, **Sign-in frequency - Every time** is applied automatically and is required for risk remediation.

1. Under **Enable policy**, select **Report-only**.

	!IMAGE[eqj749qu.png](instructions367784/eqj749qu.png)

    > [!Important] For this lab, keep the pilot group empty and the policy **Report-only** to avoid affecting the lab environment.
    >
    > In your own tenant, verify the settings and <[review report-only results](https://learn.microsoft.com/en-us/entra/identity/conditional-access/concept-conditional-access-report-only#reviewing-results) before changing **Enable policy** to **On**.
    >

1. Select **Create**.

1. Open the saved policy.  
	- In **Policy details**, confirm **Report-only**, one selected group, and **All resources**.  

		!IMAGE[wjq5ydo1.png](instructions367784/wjq5ydo1.png)

1. Return to the **Zero Trust Workshop** tab.

1. Go to **Identity** > **Rollout Conditional Access with Authentication Strength controls**.

	!IMAGE[zuw1evzj.png](instructions367784/zuw1evzj.png)

1. Add the policy name, verified settings, and remaining rollout steps to **Notes**. Keep any Assessment observations.

    >[!knowledge] Before enforcing this policy in your organization, ensure users have the required authentication methods, exclude emergency access accounts, add users to the pilot group, and <[review report-only results](https://learn.microsoft.com/en-us/entra/identity/conditional-access/concept-conditional-access-report-only#reviewing-results).

1. Select **Save**.

	>[!knowledge] Phishing-resistant methods include passkeys (FIDO2) and Windows Hello for Business. Authenticator push approval or number matching alone does not meet this authentication strength.

**Key takeaway:** Phishing-resistant MFA helps prevent account takeover. User-risk remediation addresses likely compromise, while removing dormant access closes access paths that are no longer needed. Use the Workshop to plan these complementary protections.

===

## Section 4 - Devices: plan update rings and timely updates

An unpatched device can give an attacker a foothold in your environment, including access to AI tools and the data available on that device. Timely updates reduce exposure to known vulnerabilities.

The following exercise supports the Workshop's **Update Rings** task and a **14-day quality-update objective**. You'll create:

- A **Windows update ring** for installation behavior, deadlines, and grace.
- A **Windows Autopatch quality update policy** for approval, availability, and hotpatch.

<[Windows Autopatch](https://learn.microsoft.com/en-us/windows/deployment/windows-autopatch/overview/windows-autopatch-overview) can automate staged rollout using Autopatch-managed rings, with a separate quality update policy for hotpatch. This lab creates the policies manually to introduce their settings. Keep **both policies unassigned** for this lab.

> [!Important] Do not start device enrollment or Autopatch-group onboarding.

### Create an unassigned Windows update ring

References: <[Create update rings](https://learn.microsoft.com/en-us/intune/device-updates/windows/manage-update-rings) and <[Update ring settings](https://learn.microsoft.com/en-us/intune/device-updates/windows/ref-update-ring-settings).

1. In new browser tab, go to +++https://intune.microsoft.com/+++ and sign in with the following credentials:  

    >**Username**: +++@lab.CloudCredential(PromoCode).AdministrativeUsername+++  
    **Temporary Access Pass**: +++@lab.Variable(TAP)+++

1. From the left menu, select **Devices** and select **By platform** > **Windows**.

	!IMAGE[gbpcxphb.png](instructions367784/gbpcxphb.png)

1. From **Windows Devices**, select **Manage updates** > **Windows updates**.
   
1. Select the **Update rings** tab, then select **+ Create profile**.

    !IMAGE[ezq9cj4z.png](instructions367784/ezq9cj4z.png)

1. On the **Basics** tab, enter:

    - **Name:** +++ZT-Lab-Windows-Update-Ring+++
    - **Description:** +++Pilot settings for a 14-day quality-update objective.+++

1. Select **Next**.

1. On the **Update ring settings** tab, under **User experience settings**, set **Use deadline settings** to **Allow**

	- Enter the deadline and restart settings:
        - **Deadline for feature updates:** 14 days
        - **Deadline for quality updates:** 7 days
        - **Grace period:** 2 days
        - **Auto reboot before deadline:** **Yes**

		!IMAGE[az5iofi7.png](instructions367784/az5iofi7.png)

1. Select **Next**.

1. On the **Assignments** tab, leave all group assignments empty and select **Next**.

    >[!Note] Do not add groups, **All users**, or **All devices**. Leave this ring unassigned for the lab.

1. Select **Create**, then open the **ZT-Lab-Windows-Update-Ring**.

1. Scroll to **Properties**. Confirm the settings match steps 7-11 and that included and excluded groups are both empty.

    !IMAGE[svzej5po.png](instructions367784/svzej5po.png)

---

### Allow hotpatch in a separate Windows Autopatch quality update policy

Hotpatch installs eligible Windows security updates without restarting the device, so protection doesn't have to wait for a convenient restart. Periodic baseline updates still require restarts.

Hotpatch is enabled through a quality update policy alongside your update rings, including Autopatch-managed rings. The quality policy controls which updates are approved and when they become available. That timing overrides ring deferral, while ring deadlines and grace periods still apply.

Devices must meet the <[hotpatch prerequisites](https://learn.microsoft.com/windows/deployment/windows-autopatch/manage/windows-autopatch-hotpatch-updates) before deployment.

Reference: <[Windows quality update policies](https://learn.microsoft.com/windows/deployment/windows-autopatch/manage/windows-autopatch-windows-quality-update-overview).

1. From the **ZT-Lab-Windows-Update-Ring** page, return to **Windows updates**.

	!IMAGE[7s0pu50y.png](instructions367784/7s0pu50y.png)

1. Select the **Quality updates** tab at the top.

1. Select **Create** > **Windows quality update policy**.

	!IMAGE[bddfkkim.png](instructions367784/bddfkkim.png)

1. On the **Basics** tab, enter:  
    - **Name:** +++ZT-Lab-Autopatch-Hotpatch+++
    - **Description:** Leave blank.

1. Select **Next**.

1. On the **Update settings** tab, leave all settings as deault and select **Next**.

1. On the **Scope tags** tab, leave all settings as default and select **Next**.

1. On the **Assignments** tab, leave all group assignments empty and select **Next**.

1. On the **Review + create** tab, review your settings and select **Create**.

1. Open **ZT-Lab-Autopatch-Hotpatch** from **Quality updates**.

	- In **Properties**, confirm the approval settings, hotpatch **Allow**, **Default** scope tag, and no included/excluded groups.

    	!IMAGE[4ly8fwit.png](instructions367784/4ly8fwit.png)

---

### Update the Workshop task with both device configurations

1. Return to the **Zero Trust Workshop** tab.

1. Go to **Devices** > **Update Rings**.

    !IMAGE[cz1239dh.png](instructions367784/cz1239dh.png)

1. In the task pane below, set **Status** to **In Planning**.

1. Add both policy names, verified settings, and any blockers to **Notes**. Keep any Assessment observations.

1. **(Optional)** Capture next steps:
    - Check hotpatch eligibility.
    - Plan a pilot using either directly managed rings or Autopatch groups, with a quality update policy for hotpatch.
    - Compare release dates with installation and restart results, including offline and overdue devices.

1. Save your notes.

**Key takeaway:** Update rings control rollout timing and restart behavior. Autopatch can automate staged deployment, while hotpatch applies eligible security updates without a restart. Use the Workshop to plan your update approach, then measure installed updates and restart results against the 14-day objective.

===

## Section 5 - AI: review agent inventory, ownership, and access

Review the explanations and screenshots below. No tenant changes are required.

AI agents can retrieve information and perform actions using their own permissions or a signed-in user's delegated access. As organizations adopt more agents, they need visibility into which agents are in use, who owns them, and what they can access.

The Agent 365 registry in the Microsoft 365 admin center brings agent information together. The example below shows how agent details, connected tools, and activity support this review.

### Inventory, ownership, and access

- **Inventory:** Record agents and their business purpose so they can be managed throughout their lifecycle.
- **Ownership:** Assign an accountable owner responsible for the agent's use and ongoing review.
- **Access:** Apply least privilege so the agent has only the permissions needed for its work.

Ownership continues after deployment. Changes to tools, knowledge sources, or permissions need review, and agents that are no longer needed should be retired.

---

### Example - Contract Policy Expert

>**Contract Policy Expert** answers contract-policy questions. Its **Details** pane shows the description, publisher, and owner. The publisher identifies who supplied the agent; the owner is accountable for its use.
>
>The agent's purpose guides the permissions review. Answering questions about policies may require reading policy documents, but does not automatically require editing them or sending messages.
>
!IMAGE[irria3w5.png](instructions367784/irria3w5.png)

>**Data & tools** shows the configured knowledge source, retrieval tool, and contract-policy skill. Knowledge sources provide information for answers. Tools provide capabilities, such as retrieving content or performing an action.
>
Together, these details explain how the agent carries out its work and which connections need an access review.
>
!IMAGE[ir3e8ry2.png](instructions367784/ir3e8ry2.png)

>**Activity** shows active users, sessions, exceptions, and trends. These metrics help identify adoption, changes in usage, and operational issues that may need investigation.
>
!IMAGE[bwx2h6mr.png](instructions367784/bwx2h6mr.png)

---

### Understand agent permissions

The identity used for each operation determines which permissions apply:

- **Delegated access:** The agent acts on a signed-in person's behalf. Access is limited by that person's permissions and the delegated scopes granted for the operation.
- **Application access:** The agent uses permissions assigned to its own identity, without requiring a signed-in person. Those permissions need review independently of user access.

An agent can use different access patterns for different operations. A permissions review considers both the allowed actions, such as read or write, and the resources those actions apply to.

The screenshots show configuration and usage, not a permissions review or an access test. They don't establish whether this agent has excess access or whether its answers are correct.

The <[Workshop's AI security guidance](https://learn.microsoft.com/en-us/security/zero-trust/workshop-zero-trust-ai-security) connects inventory and agent registration with ownership, access controls, and continuous monitoring. These are ongoing responsibilities as agents and their capabilities change.

**Key takeaway:** Know the agent's job, identify its owner, and verify that its access matches its purpose.

### Learn more

- <[Agent registry](https://learn.microsoft.com/en-us/microsoft-agent-365/admin/agent-registry-overview)
- <[Agent details and permissions](https://learn.microsoft.com/en-us/microsoft-agent-365/admin/agent-details#agent-permissions)
- <[Agent access: its own identity or a person's behalf](https://learn.microsoft.com/en-us/microsoft-agent-365/guidance/agent-authority)
- <[Microsoft Agent 365 overview](https://learn.microsoft.com/en-us/microsoft-agent-365/overview)

===

## Section 6 - Data: review classification and protection

Microsoft 365 Copilot uses information that a user is permitted to access. If sensitive content is shared too broadly, Copilot can make that content easier to discover and use.

Microsoft Purview Data Security Posture Management (DSPM) helps identify potential oversharing and recommends actions to reduce it. The example below follows a finding from assessment results to sharing and protection options.

### Classification and protection

- **Sensitivity labels** classify content according to its sensitivity and handling requirements. Depending on their configuration, labels can also apply protection such as encryption.
- **Sharing permissions** determine who can access a file or site.
- **Encryption** can restrict who can open content and what they can do with it.
- **Data Loss Prevention (DLP)** policies can restrict the use of labeled content in supported Copilot and agent experiences.

A label name such as **Confidential** does not explain all the protections applied to a file. Access depends on the sharing permissions and the label's configured protection settings.

---

### Example - Review access to a classified file

>**SP Oversharing Assessment** shows approximately 23.2K unlabeled items and 101 potentially overshared items. The first count helps identify content that may need classification. The second highlights content whose audience may be broader than intended.
>
These are findings within the assessment's scope, not confirmation that every unlabeled item is sensitive or that a data leak occurred.
>
!IMAGE[4aankh3x.png](instructions367784/4aankh3x.png)

>**Test document for labeling.docx** has a **Confidential/All employees** label and an **Everyone** sharing link flagged for review. The label identifies the classification, while the link provides a way to access the file.
>
An appropriate response depends on the link's actual audience, the business need for sharing, and any encryption applied. The displayed **Everyone** text alone does not establish anonymous access.
>
!IMAGE[lxomgj5a.png](instructions367784/lxomgj5a.png)

>The site's **Protect** tab provides guidance to **Exclude Copilot and agents from processing** through a label-based DLP policy. This can restrict AI processing of selected content while leaving file access governed by its existing permissions and protection.
>
!IMAGE[4o5bw6o2.png](instructions367784/4o5bw6o2.png)
>
The <[review-actions view](instructions359866/17b-dspm-review-actions.png) includes an option to remove a sharing link. Removing that link closes one access path. Access granted through groups, other links, or direct permissions needs separate consideration.

---

### Match protection to the finding

- **Classification gaps** call for an appropriate label based on the content and handling requirements.
- **Oversharing** calls for correcting permissions or links that grant unnecessary access.
- **Restrictions on AI use** call for an applicable DLP policy, rather than assuming a label alone excludes content from processing.

These controls can work together. In a deployment, testing checks that intended users retain access, unintended users cannot access the content, and Copilot processing follows the configured policy. This example shows findings and available guidance, not applied sharing changes, verified encryption, or a tested DLP policy.

The Workshop guidance follows the same progression: <[Define the taxonomy](https://microsoft.github.io/zerotrustassessment/docs/workshop-guidance/data/RMT_006), <[manually classify sensitive assets](https://microsoft.github.io/zerotrustassessment/docs/workshop-guidance/data/RMT_008), then <[protect critical assets](https://microsoft.github.io/zerotrustassessment/docs/workshop-guidance/data/RMT_025). The classification pilot starts without usage restrictions. Protection is planned separately.

**Key takeaway:** Before expanding Copilot, classify sensitive data, confirm who can access it, and verify its protection.

### Learn more

- <[DSPM data risk assessments and remediation](https://learn.microsoft.com/en-us/purview/data-security-posture-management-oversharing)
- <[Sensitivity labels](https://learn.microsoft.com/en-us/purview/sensitivity-labels)
- <[Apply encryption using sensitivity labels](https://learn.microsoft.com/en-us/purview/encryption-sensitivity-labels)
- <[Copilot permissions, labels, and encryption](https://learn.microsoft.com/en-us/copilot/plan/architecture-data-protection-auditing)
- <[Secure data with Zero Trust](https://learn.microsoft.com/en-us/security/zero-trust/deploy/data)

===

## Section 7 - Review your Workshop action plan

Your Workshop Progress Report brings the task statuses and notes from this lab together. Use it alongside the sample assessment results to review findings and plan next steps.

1. Return to the **Zero Trust Workshop** tab.

1. Open each of the following tasks:
    - **Identity** > **Rollout Conditional Access with Authentication Strength controls**.
    - **Devices** > **Update Rings**.

1. Keep both tasks **In Planning** while testing and rollout remain. Save any changes to your notes.

1. Select **Actions** > **Report** from the Workshop's upper-right hand corner.

	!IMAGE[tgg20eit.png](instructions367784/tgg20eit.png)

	- The report will open in a new tab.

1. Under **Filter by Pillar**, select **Identity** and review the **Implementation Roadmap** section.

	- Compare its recommendations with your next steps.  
    - Expand the relevant pillar row within a timeframe to see individual tasks. 
    
    	>[!note] In this example, the Identity task appears under **30 Days**, and **Update Rings** appears under **Immediate**. Timeframes are planning guidance, not deployment commitments.
		>
        !IMAGE[2ah8ig1i.png](instructions367784/2ah8ig1i.png)

1. Go to **Task Summary (Reviewed tasks)**.

	- Review completion totals and breakdowns by pillar and functional area. Individual tasks appear under **Workshop Notes**.

1. Review **Status Distribution**.
   The report shows **In Planning** tasks as **Planned**, not completed.

    !IMAGE[91qfy02d.png](instructions367784/91qfy02d.png)

1. Select **Devices** under **Filter by Pillar** and review the same three areas. 

	>[!note] The **Update Rings** task's note covers both device policies.

1. Set the pillar filter to **All** for a combined report.

	!IMAGE[la3ctl5g.png](instructions367784/la3ctl5g.png)

1. Go to **Workshop Notes** at the bottom and expand the relevant pillar row to find:
    - **Rollout Conditional Access with Authentication Strength controls (RMI_141)**.
    - **Update Rings (DEV-092)**.

1. Expand both rows to review the notes you saved.

	!IMAGE[t49ewjoe.png](instructions367784/t49ewjoe.png)

1. Choose one improvement to take back to your organization. Its owner, target date, and measures of progress can be agreed with the relevant stakeholders.

>[!Note] The report may include unreviewed recommendations. Its percentages and **Top Risks** summarize Workshop planning data, not a live tenant assessment.

===

## Section 8 - Review and next steps

### Review

Review how the lab's activities support your Zero Trust roadmap and secure AI adoption:

| Deployment area | What you practiced or reviewed | Implementation next step |
|---|---|---|
| Phishing-resistant authentication | Created a scoped, report-only authentication policy. | Prepare methods and test with a pilot group. |
| Remove risky and dormant access | Added user-risk remediation to the authentication policy and reviewed how sign-in activity identifies dormant accounts. | Pilot risk remediation and remove access that is no longer needed. |
| Patch devices within 14 days | Created an unassigned update ring and quality update policy with hotpatch allowed. | Check eligibility, pilot both policies, and measure installation and restarts. |
| Inventory agents, owners, and access | Reviewed agent details, configured tools, and usage. | Confirm accountable owners and check permissions against access to resources. |
| Classify and protect data | Reviewed potential oversharing of a labeled file and DLP options for Copilot. | Confirm effective access and test appropriate protection. |

**Continue your Zero Trust journey:** Assess your environment, prioritize improvements with **First**, **Then**, and **Next**, and agree on actions, owners, and target dates. Reassess and use deployment results to measure progress.

**End of lab**

---

## Additional resources

- <[Zero Trust Assessment demo](https://microsoft.github.io/zerotrustassessment/demo/)
- <[Zero Trust Workshop](https://zerotrust.microsoft.com/)
- <[Microsoft Zero Trust guidance](https://learn.microsoft.com/en-us/security/zero-trust/)
- <[Microsoft Zero Trust overview](https://learn.microsoft.com/en-us/security/zero-trust/zero-trust-overview)