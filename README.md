Mini Helpdesk / Request Management System
Full Step-by-Step Testing Scenarios with Corrected Examples
ASP.NET Core MVC (.NET 9) • SQL Server • EF Core
Prepared on 11 May 2026

1. Purpose of this document
This document gives you a practical testing plan for the full Helpdesk task: login/logout, role-based access, request creation, edit/view flow, attachment upload, admin request management, search/filter, validation, exception handling, logging, API verification, database checks, and responsive UI testing.
The scenarios below are written so you can execute them manually in the browser, in SQL Server, and in Postman. Each scenario includes example values and the exact result you should expect.
2. Assumptions used in the examples
•	Authentication uses ASP.NET Core cookie authentication.
•	Seed roles are exactly: Admin and Employee.
•	Seed users are available for testing.
•	Request statuses are: New, InProgress, Resolved, Closed.
•	Request priorities are: Low, Medium, High.
•	Attachments are stored on disk and metadata is stored in the Attachments table.
•	Request number is generated safely after the request is saved, for example: REQ-20260511-000123.
3. Recommended seed data / test accounts
Role	Full Name	Email	Password
Admin	System Admin	admin@test.com	Admin@123
Employee	Test Employee	employee@test.com	Employee@123

4. Pre-test checklist
•	Run database migrations successfully.
•	Confirm the Users, Roles, Requests, and Attachments tables exist.
•	Start the application and verify the login page opens.
•	Confirm wwwroot/uploads/requests (or the configured folder) is writable.
•	Prepare one valid file to upload, for example test-file.pdf under 5 MB.
•	Prepare one invalid file example if you want to test validation, for example malware.exe or a file larger than 5 MB.
5. Quick route map to verify before testing
•	/Account/Login
•	/Requests/Index
•	/Requests/Create
•	/Requests/Edit/{id}
•	/Requests/Details/{id}
•	/Admin/Requests
•	/api/requests
•	/api/requests/{id}/status
6. Scenario summary
Scenario ID	Module	Main purpose
TS-01	Authentication	Employee login with valid credentials
TS-02	Authentication	Invalid login attempt
TS-03	Authorization	Role-based access and access denied
TS-04	Authentication	Logout and protected page access
TS-05	Request Management	Create request with valid attachment
TS-06	Validation	Create request with missing required fields
TS-07	Request Management	Edit own request
TS-08	Business Rules	Prevent editing Resolved/Closed requests
TS-09	Request Management	View details and attachment
TS-10	Authorization	Employee cannot edit another employee request
TS-11	Admin	Admin views all requests
TS-12	Admin	Filter by status, priority, and date range
TS-13	Admin	Assign request to employee
TS-14	Admin	Update request status
TS-15	Logging/Error Handling	Application logging and global error page
TS-16	API	GET all requests
TS-17	API	Create request via multipart/form-data
TS-18	API	Update request status via API
TS-19	Database	Database integrity and relationship checks
TS-20	UI	Responsive layout and visual verification
TS-21	Regression	Complete end-to-end business flow
TS-01 — Employee login with valid credentials
Objective: Verify that an Employee can log in successfully and is redirected to the request list page.
Preconditions: Application is running and the employee seed account exists.
Step	Action	Example Input / Notes	Expected Result
1	Open the login page.	Navigate to /Account/Login	Login screen is displayed.
2	Enter employee credentials.	Email: employee@test.com
Password: Employee@123	Inputs accept the values without validation errors.
3	Click Login.	Submit the form	Authentication succeeds and the user is redirected to /Requests/Index.
4	Verify UI after login.	Check navbar	Navbar shows My Requests, Create Request, and Logout. Admin menu is not shown.
5	Verify cookie/session.	Browser dev tools optional	Auth cookie exists and protected pages are now accessible.
Correction / Important Note: If login succeeds but role-based menus are wrong, the usual root cause is a missing or incorrect role claim.
TS-02 — Invalid login attempt
Objective: Verify that invalid credentials do not sign the user in.
Preconditions: Application is running.
Step	Action	Example Input / Notes	Expected Result
1	Open the login page.	/Account/Login	Login screen is displayed.
2	Enter invalid password.	Email: employee@test.com
Password: Wrong@123	Form submits normally.
3	Click Login.	Submit the form	User remains on the login page.
4	Check validation/message.	Read summary area	A generic message such as "Invalid email or password." is shown.
5	Check authorization state.	Try /Requests/Index manually	User is redirected back to Login because authentication did not happen.
Correction / Important Note: The correct behavior is to show a generic failure message. Do not reveal whether the email or password was wrong.
TS-03 — Role-based access and access denied
Objective: Verify that Employee and Admin see only the pages they are allowed to access.
Preconditions: Both Admin and Employee accounts exist.
Step	Action	Example Input / Notes	Expected Result
1	Log in as Employee.	employee@test.com / Employee@123	Employee reaches My Requests.
2	Try to open the admin page directly.	Navigate to /Admin/Requests	Access is denied or user is redirected to /Account/AccessDenied.
3	Log out.	Use the Logout button	Session ends.
4	Log in as Admin.	admin@test.com / Admin@123	Admin reaches the system successfully.
5	Open /Admin/Requests.	Direct navigation	Page opens and all requests are visible.
Correction / Important Note: Corrected example: role names must match exactly. If the database stores "admin" but the attribute is [Authorize(Roles = "Admin")], authorization may fail.
TS-04 — Logout and protected page access
Objective: Verify that Logout removes the authenticated session and protected pages are blocked again.
Preconditions: User is logged in already.
Step	Action	Example Input / Notes	Expected Result
1	Click Logout.	POST /Account/Logout	User is redirected to the Login page.
2	Try to revisit a protected page.	Navigate to /Requests/Index	User is redirected to Login.
3	Use browser Back button.	Return to a previously protected page	Page should not be usable without re-authentication.
Correction / Important Note: If a protected page still opens after logout, check cookie invalidation and middleware order in Program.cs.
TS-05 — Create request with valid attachment
Objective: Verify that an employee can create a new request with a valid file attachment.
Preconditions: Employee is logged in and has a valid file such as test-file.pdf.
Step	Action	Example Input / Notes	Expected Result
1	Open Create Request page.	/Requests/Create	Create form is displayed.
2	Fill valid request data.	Request Type: IT Support
Service Category: Software
Subject: Outlook not opening
Description: Outlook closes immediately after splash screen.
Priority: High	All fields accept values.
3	Upload valid file.	Attachment: test-file.pdf (under 5 MB)	File input accepts the file.
4	Submit the request.	Click Submit Request	User is redirected to Details page for the new request.
5	Verify generated values.	Check details page	Request Number is generated, Status is New, Created Date is set, attachment appears in the list.
6	Verify persistence.	Open /Requests/Index	New request is visible at the top of the list.
Correction / Important Note: Corrected example: RequestNumber should be generated after SaveChanges using the actual Id, not with MAX(Id) + 1.
TS-06 — Create request validation with missing required fields
Objective: Verify that the create form blocks invalid submissions and shows field-level validation errors.
Preconditions: Employee is logged in.
Step	Action	Example Input / Notes	Expected Result
1	Open Create Request.	/Requests/Create	Form loads.
2	Leave required fields empty.	Keep Subject and Description empty	No client-side crash occurs.
3	Click Submit Request.	Submit empty or partially empty form	Form does not redirect.
4	Check messages.	Read validation summary and field messages	Required field messages are shown for missing fields.
5	Verify database state.	Open list or query DB	No new request record is created.
Correction / Important Note: The correct behavior is to return the same view with ModelState errors. Do not create partial records in the database.
TS-07 — Edit own request
Objective: Verify that an employee can edit a request they created while it is still editable.
Preconditions: Employee has at least one request with status New or InProgress.
Step	Action	Example Input / Notes	Expected Result
1	Open My Requests.	/Requests/Index	Employee sees own requests only.
2	Click Edit on an editable request.	Choose a New or InProgress request	Edit page opens with existing values pre-filled.
3	Change fields.	Subject: Outlook still not opening
Priority: Medium	Form values change successfully.
4	Save changes.	Click Save Changes	User is redirected to Details page.
5	Verify updated data.	Read Details or Index page	Changed subject and priority are stored. UpdatedDate is set if implemented.
Correction / Important Note: If the wrong request is edited, the root cause is usually missing ownership validation or missing id binding.
TS-08 — Prevent editing Resolved or Closed requests
Objective: Verify that business rules prevent editing requests that are already finalized.
Preconditions: Have one request in Resolved or Closed status.
Step	Action	Example Input / Notes	Expected Result
1	Open My Requests.	/Requests/Index	List page loads.
2	Attempt to edit finalized request.	Navigate to /Requests/Edit/{id}	System blocks the action.
3	Check response.	Browser result or message	Request is rejected with BadRequest or the Edit button is not shown in the UI.
Correction / Important Note: This is a business rule test. Hiding the Edit button in the UI is not enough; the server action must also reject the request.
TS-09 — View request details and attachment
Objective: Verify that Details page shows all important request information and supports attachment download.
Preconditions: At least one request exists with an attachment.
Step	Action	Example Input / Notes	Expected Result
1	Open Details page.	/Requests/Details/{id}	Request details page opens.
2	Check header and summary.	Observe request number and status panel	Request Number, Priority, Status, Created By, Assigned To, and Created Date are displayed.
3	Check description area.	Read the description block	Full description is readable and not cut off.
4	Check attachment section.	Click Download	Attachment opens or downloads successfully.
Correction / Important Note: A common bug is saving only the original file name and losing the actual storage path. The attachment link should use the stored relative path.
TS-10 — Employee cannot edit another employee request
Objective: Verify authorization and ownership checks for edit access.
Preconditions: Database contains a request created by another user.
Step	Action	Example Input / Notes	Expected Result
1	Log in as Employee A.	employee@test.com / Employee@123	Employee session starts.
2	Try to open another user request manually.	Navigate to /Requests/Edit/{foreignRequestId}	Server rejects the request.
3	Check result.	Browser response	Forbid result, Access Denied, or another protected response is returned.
Correction / Important Note: Corrected example: [Authorize] alone is not enough. The action must also validate CreatedByUserId == currentUserId unless the role is Admin.
TS-11 — Admin views all requests
Objective: Verify that Admin can see requests from all employees in one page.
Preconditions: Admin is logged in and multiple requests exist.
Step	Action	Example Input / Notes	Expected Result
1	Open Admin request page.	/Admin/Requests	Admin page loads.
2	Inspect table data.	Observe Created By column	Requests from multiple users appear.
3	Compare with employee page.	Open employee session separately if needed	Admin list is broader than the employee list.
Correction / Important Note: If Admin sees only their own requests, the query probably still filters by current user when it should not.
TS-12 — Admin filters by status, priority, and date range
Objective: Verify admin search and filtering behavior, including the corrected date-range logic.
Preconditions: Admin is logged in and multiple requests exist with mixed statuses, priorities, and dates.
Step	Action	Example Input / Notes	Expected Result
1	Filter by status.	Status = New	Only requests with status New are shown.
2	Filter by priority.	Priority = High	Only high priority requests are shown.
3	Filter by date range.	FromDate = 2025-05-01
ToDate = 2025-05-31	Requests from 1 May through the full day of 31 May are included.
4	Combine filters.	Status = InProgress, Priority = Medium	Only requests matching all selected criteria appear.
5	Reset filters.	Click Reset	Full list returns.
Correction / Important Note: Corrected example: use CreatedDateUtc < ToDate.Date.AddDays(1) instead of <= ToDate. That avoids missing records created later on the ToDate day.
