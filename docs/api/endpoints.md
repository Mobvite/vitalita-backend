# Vitalita API – Endpoint reference (Sprint 3)

- Base URL (local): `http://localhost:5240/api/v1`
- OpenAPI document: `/openapi/v1.json` · Scalar: `/scalar`
- Deployed URL: _(to be completed when the deployment is published)_

**Conventions**

- Authentication: `Authorization: Bearer <token>` (JWT, 15 minutes). Endpoints marked **Public** do not need it.
- JSON in camelCase, enums as strings, UTC instants ending in `Z`, date-only fields as `yyyy-MM-dd`.
- Lists are plain arrays. Filters are query parameters; several ids are sent as `?id=1&id=2`.
- Errors use `application/problem+json` with a `message` field. Language: `Accept-Language: es` or `en`.
- Access rules: the **owning caregiver** (or an Admin) can write; a **family member with an active access** can only read.

## 1. Summary

| # | Method | Route | Access | User stories | Success |
|---|---|---|---|---|---|
| 1 | POST | `/authentication/sign-up` | Public | US05, US31 | 201 |
| 2 | POST | `/authentication/sign-in` | Public | US06 | 200 |
| 3 | GET | `/authentication/me` | Bearer | US06 | 200 |
| 4 | POST | `/authentication/refresh` | Bearer | US06 | 200 |
| 5 | GET | `/users` | Public with `?email=`; Admin without it | US06 | 200 |
| 6 | POST | `/users` | Admin | – (administration) | 201 |
| 7 | GET | `/users/{id}` | Bearer (self or Admin) | – (administration) | 200 |
| 8 | PUT | `/users/{id}` | Bearer (self or Admin) | – (administration) | 200 |
| 9 | DELETE | `/users/{id}` | Admin | – (administration) | 204 |
| 10 | GET | `/caregiver-profiles?userId=` | Bearer (own profile) | US35 | 200 |
| 11 | GET | `/caregiver-profiles/{id}` | Bearer (owner, or family with active access) | US35 | 200 |
| 12 | POST | `/caregiver-profiles` | Bearer (Caregiver) | US05 | 201 |
| 13 | PUT | `/caregiver-profiles/{id}` | Bearer (owner) | US35 | 200 |
| 14 | GET | `/family-member-profiles?userId=` / `?id=` | Bearer | US31 | 200 |
| 15 | GET | `/family-member-profiles/{id}` | Bearer | US31 | 200 |
| 16 | POST | `/family-member-profiles` | Bearer (FamilyMember with a pending invitation) | US31 | 201 |
| 17 | PUT | `/family-member-profiles/{id}` | Bearer (owner) | US31 | 200 |
| 18 | GET | `/older-adults?caregiverId=` / `?id=` | Bearer | US08, US10 | 200 |
| 19 | GET | `/older-adults/{id}` | Bearer (owning caregiver, or family with active access) | US08 | 200 |
| 20 | POST | `/older-adults` | Bearer (Caregiver) | US07 | 201 |
| 21 | PUT | `/older-adults/{id}` | Bearer (owning caregiver) | US09 | 200 |
| 22 | GET | `/family-access?olderAdultId=` / `?familyMemberId=&status=` / `?invitationCode=` | Bearer; **Public** only with `?invitationCode=` | US32, US31 | 200 |
| 23 | GET | `/family-access/{id}` | Bearer | US32 | 200 |
| 24 | POST | `/family-access` | Bearer (owning caregiver) | US11 | 201 |
| 25 | PUT | `/family-access/{id}` | Bearer (invitee accepts; owning caregiver revokes) | US31, US32 | 200 |
| 26 | GET | `/daily-reports?olderAdultId=` | Bearer | US13, US22 | 200 |
| 27 | GET | `/daily-reports/{id}` | Bearer | US13 | 200 |
| 28 | POST | `/daily-reports` | Bearer (owning caregiver) | US13 | 201 |
| 29 | PUT | `/daily-reports/{id}` | Bearer (owning caregiver) | US13 | 200 |
| 30 | GET | `/vital-signs?olderAdultId=` | Bearer | US14, US22 | 200 |
| 31 | GET | `/vital-signs/{id}` | Bearer | US14 | 200 |
| 32 | POST | `/vital-signs` | Bearer (owning caregiver) | US14 | 201 |
| 33 | PUT | `/vital-signs/{id}` | Bearer (owning caregiver) | US14 | 200 |
| 34 | GET | `/medications?olderAdultId=[&active=]` | Bearer | US15, US26 | 200 |
| 35 | GET | `/medications/{id}` | Bearer | US15 | 200 |
| 36 | POST | `/medications` | Bearer (owning caregiver) | US15 | 201 |
| 37 | PUT | `/medications/{id}` | Bearer (owning caregiver) | US15 | 200 |
| 38 | GET | `/medication-administrations?olderAdultId=[&medicationId=]` | Bearer | US15 | 200 |
| 39 | GET | `/medication-administrations/{id}` | Bearer | US15 | 200 |
| 40 | POST | `/medication-administrations` | Bearer (owning caregiver) | US15 | 201 |
| 41 | PUT | `/medication-administrations/{id}` | Bearer (owning caregiver) | US15 | 200 |
| 42 | GET | `/medical-appointments?olderAdultId=[&status=]` | Bearer | US16, US17 | 200 |
| 43 | GET | `/medical-appointments/{id}` | Bearer | US16 | 200 |
| 44 | POST | `/medical-appointments` | Bearer (owning caregiver) | US16 | 201 |
| 45 | PUT | `/medical-appointments/{id}` | Bearer (owning caregiver) | US17 | 200 |
| 46 | GET | `/medical-exams?olderAdultId=[&category=&status=]` | Bearer | US18 | 200 |
| 47 | GET | `/medical-exams/{id}` | Bearer | US18 | 200 |
| 48 | POST | `/medical-exams` | Bearer (owning caregiver) | US18 | 201 |
| 49 | PUT | `/medical-exams/{id}` | Bearer (owning caregiver) | US18 | 200 |
| 50 | GET | `/care-activities?olderAdultId=[&activityType=]` | Bearer | US20 | 200 |
| 51 | GET | `/care-activities/{id}` | Bearer | US20 | 200 |
| 52 | POST | `/care-activities` | Bearer (owning caregiver) | US20 | 201 |
| 53 | PUT | `/care-activities/{id}` | Bearer (owning caregiver) | US20 | 200 |
| 54 | GET | `/reminders?olderAdultId=[&status=&type=]` | Bearer | US25, US33 | 200 |
| 55 | GET | `/reminders/{id}` | Bearer | US25 | 200 |
| 56 | POST | `/reminders` | Bearer (owning caregiver) | US34 | 201 |
| 57 | PUT | `/reminders/{id}` | Bearer (owning caregiver) | US25 | 200 |
| 58 | GET | `/notifications?recipientUserId=[&status=]` | Bearer (own) | US24 | 200 |
| 59 | GET | `/notifications/{id}` | Bearer (recipient) | US24 | 200 |
| 60 | POST | `/notifications` | Bearer (owning caregiver) | US24 | 201 |
| 61 | PUT | `/notifications/{id}` | Bearer (recipient, to mark it as read) | US24 | 200 |
| 62 | GET | `/clinical-assets?olderAdultId=[&assetType=]` | Bearer | US19 | 200 |
| 63 | GET | `/clinical-assets/{id}` | Bearer | US19 | 200 |
| 64 | POST | `/clinical-assets` | Bearer (owning caregiver) | US19 | 201 (415 for other file types) |
| 65 | PUT | `/clinical-assets/{id}` | Bearer (owning caregiver) | US19 | 200 |
| 66 | GET | `/exam-evidences?examId=&examId=` | Bearer | US19 | 200 |
| 67 | GET | `/exam-evidences/{id}` | Bearer | US19 | 200 |
| 68 | POST | `/exam-evidences` | Bearer (owning caregiver) | US19 | 201 |
| 69 | PUT | `/exam-evidences/{id}` | Bearer (owning caregiver) | US19 | 200 |
| 70 | GET | `/emergency-reports?olderAdultId=[&status=]` | Bearer | US37 | 200 |
| 71 | GET | `/emergency-reports/{id}` | Bearer | US37 | 200 |
| 72 | POST | `/emergency-reports` | Bearer (owning caregiver or family with active access) | US37 | 201 |
| 73 | PUT | `/emergency-reports/{id}` | Bearer (author) | US37 | 200 |
| 74 | GET | `/plans[?active=true]` | Public | US28 | 200 |
| 75 | GET | `/plans/{id}` | Public | US28 | 200 |
| 76 | GET | `/subscriptions[?userId=]` | Bearer (own) | US28 | 200 |
| 77 | GET | `/subscriptions/{id}` | Bearer (owner) | US28 | 200 |
| 78 | POST | `/subscriptions` | Bearer | US28 | 201 |
| 79 | PUT | `/subscriptions/{id}` | Bearer (owner, to cancel) | US28 | 200 |
| 80 | GET | `/payments[?subscriptionId=&subscriptionId=]` | Bearer (own subscriptions) | US38 | 200 |
| 81 | GET | `/payments/{id}` | Bearer (owner) | US38 | 200 |
| 82 | POST | `/payments` | Bearer (owner of the subscription) | US29 | 201 (402 when declined) |

Utility: `GET /health` (outside `/api/v1`, Public) returns `200 {"status":"Healthy"}`; it is used by the hosting platform.

## 2. IAM

### POST `/authentication/sign-up` (Public)

Role can be `Caregiver` or `FamilyMember`; `Admin` is rejected with 400.

```json
{ "email": "andrea.mendoza@vitalita.pe", "password": "Vitalita123", "role": "Caregiver" }
```

Response `201 Created` (header `Location`):

```json
{
  "id": 1,
  "email": "andrea.mendoza@vitalita.pe",
  "role": "Caregiver",
  "status": "Active",
  "createdAt": "2026-11-11T15:00:00Z",
  "lastLoginAt": null
}
```

### POST `/authentication/sign-in` (Public) and POST `/authentication/refresh` (Bearer, no body)

Sign-in request: `{ "email": "andrea.mendoza@vitalita.pe", "password": "Vitalita123" }`.
Both return `200 OK`:

```json
{
  "id": 1,
  "email": "andrea.mendoza@vitalita.pe",
  "role": "Caregiver",
  "status": "Active",
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
}
```

Wrong credentials or inactive account: `401`.

### GET `/authentication/me` (Bearer)

`200 OK` with the same user object as sign-up (`id`, `email`, `role`, `status`, `createdAt`, `lastLoginAt`).

### Users

- `GET /users?email=andrea.mendoza@vitalita.pe` (Public lookup) → `200 [ { "id": 1, "email": "andrea.mendoza@vitalita.pe" } ]`.
- `GET /users` (Admin, no filter) → `200` array of user objects (as above).
- `GET /users/{id}` → `200` user object. Admin can read anyone; other users only themselves.
- `POST /users` (Admin) → `201` user object. Body: `{ "email": "...", "password": "...", "role": "Caregiver" }`.
- `PUT /users/{id}` → `200` user object. Body: `{ "email": "...", "role": "Caregiver", "status": "Active", "password": "..." }` (`password` optional). Nobody can change their own role or status.
- `DELETE /users/{id}` (Admin) → `204 No Content`. It is a soft delete: the user becomes `Inactive`.

## 3. Profiles

POST and PUT bodies are the same object as the response, **without `id`**.

### Caregiver profile – `/caregiver-profiles`

`GET /caregiver-profiles?userId=1` → `200 [ ... ]`; `GET /caregiver-profiles/1` → `200 { ... }`; `POST` → `201`; `PUT /caregiver-profiles/1` → `200`.

```json
{
  "id": 1,
  "userId": 1,
  "firstName": "Andrea",
  "lastName": "Mendoza",
  "phoneNumber": "987654321",
  "professionalTitle": "Licenciada en Enfermería",
  "bio": "Enfermera con 12 años de experiencia en cuidado geriátrico domiciliario.",
  "photoUrl": "",
  "certifications": ["Cuidado geriátrico", "Primeros auxilios"]
}
```

`userId` cannot be changed on PUT (409). One profile per user (409 if it already exists).

### Family member profile – `/family-member-profiles`

`GET /family-member-profiles?userId=2` or `?id=1&id=3` → `200 [ ... ]`.

```json
{ "id": 1, "userId": 2, "firstName": "Renzo", "lastName": "Rodríguez", "phoneNumber": "987111222", "photoUrl": "" }
```

`photoUrl` is optional: empty, or an `http(s)` URL of up to 500 characters (same rule as the caregiver photo).

### Older adult – `/older-adults`

`GET /older-adults?caregiverId=1` or `?id=1&id=2` → `200 [ ... ]`. On PUT, `status` is required; on POST it defaults to `Active`.

```json
{
  "id": 1,
  "caregiverId": 1,
  "firstName": "María",
  "lastName": "Rodríguez",
  "birthDate": "1948-03-12",
  "documentNumber": "40218463",
  "bloodType": "O+",
  "allergies": ["Penicilina"],
  "chronicConditions": ["Hipertensión arterial", "Diabetes tipo 2"],
  "emergencyContact": { "name": "Renzo Rodríguez", "phoneNumber": "987111222", "relationship": "Son" },
  "observations": "Requiere asistencia para caminar distancias largas.",
  "status": "Active",
  "photoUrl": ""
}
```

`status`: `Active`, `Inactive` or `Archived` (there is no DELETE; an older adult is archived with a PUT). `caregiverId` cannot be changed (409).
`photoUrl` is optional: empty, or an `http(s)` URL of up to 500 characters (same rule as the caregiver photo).

### Family access (invitations) – `/family-access`

Complete resource (`GET` with token, `GET /{id}`, response of POST and PUT):

```json
{
  "id": 1,
  "olderAdultId": 1,
  "familyMemberId": null,
  "invitedEmail": "carla.rodriguez@correo.pe",
  "invitationCode": "VITA-7KQ2M9XH",
  "relationship": "Daughter",
  "status": "Pending",
  "invitedAt": "2026-11-11T15:00:00Z",
  "acceptedAt": null,
  "expiresAt": "2026-11-18T15:00:00Z"
}
```

`POST /family-access` (owning caregiver). The server generates the code, sets `Pending` and an expiry of 7 days:

```json
{ "olderAdultId": 1, "invitedEmail": "carla.rodriguez@correo.pe", "relationship": "Daughter" }
```

`PUT /family-access/1` – the invitee accepts (`Active`) or the caregiver revokes (`Revoked`):

```json
{ "status": "Active", "familyMemberId": 1, "relationship": "Daughter" }
```

`GET /family-access?invitationCode=VITA-7KQ2M9XH` (**Public**) returns only the minimal data, or `[]` when the code does not exist, was revoked or has expired:

```json
[
  {
    "id": 1,
    "invitedEmail": "carla.rodriguez@correo.pe",
    "invitationCode": "VITA-7KQ2M9XH",
    "relationship": "Daughter",
    "status": "Pending",
    "expiresAt": "2026-11-18T15:00:00Z"
  }
]
```

`relationship`: `Son`, `Daughter`, `Spouse`, `Grandchild`, `Sibling` or `Other`. `status`: `Pending`, `Active` or `Revoked` (`Revoked` is final).

## 4. Monitoring

All lists are filtered with `?olderAdultId=`. Reading requires access to the older adult (owning caregiver or family with active access); writing requires the owning caregiver.

### Daily reports – `/daily-reports`

`recordedByUserId` is taken from the token; any value sent by the client is ignored.

```json
{
  "id": 1,
  "olderAdultId": 1,
  "recordedByUserId": 1,
  "reportDate": "2026-11-11T20:00:00Z",
  "mood": "Good",
  "generalCondition": "Stable",
  "observations": "Durmió bien y almorzó completo."
}
```

`mood`: `VeryGood`, `Good`, `Neutral`, `Bad`, `VeryBad`. `generalCondition`: `Stable`, `Attention`, `Critical`. A future date is rejected (400).

### Vital signs – `/vital-signs`

The `unit` is derived from `type`; the value sent by the client is ignored. `secondaryValue` is required only for `BloodPressure`.

```json
{
  "id": 1,
  "olderAdultId": 1,
  "type": "BloodPressure",
  "value": 120,
  "secondaryValue": 80,
  "unit": "mmHg",
  "measuredAt": "2026-11-11T13:00:00Z"
}
```

Valid ranges: `HeartRate` 20–250, `BloodPressure` 50–260 / 30–160 (systolic greater than diastolic), `OxygenSaturation` 50–100, `Temperature` 30–45, `Glucose` 20–600.

### Medications – `/medications`

`GET /medications?olderAdultId=1&active=true` → `200 [ ... ]`. There is no DELETE: a medication is deactivated with a PUT (`"active": false`).

```json
{
  "id": 1,
  "olderAdultId": 1,
  "name": "Losartán",
  "dosage": "50 mg",
  "frequency": "Cada 12 horas",
  "scheduleTimes": ["08:00", "20:00"],
  "instructions": "Tomar con el almuerzo.",
  "active": true
}
```

`scheduleTimes` has 1 to 12 values in `HH:mm` format; they are stored sorted and without duplicates.

### Medication administrations – `/medication-administrations`

A dose given (or skipped). `recordedByUserId` comes from the token. `medicationId` must be a medication of the same
older adult (400), `administeredAt` cannot be in the future, and the same dose (same `medicationId`, `scheduledTime` and
Peru calendar day) cannot be registered twice (409). `olderAdultId` and `medicationId` cannot change (409).

```json
{
  "id": 1,
  "medicationId": 1,
  "olderAdultId": 1,
  "recordedByUserId": 1,
  "scheduledTime": "08:00",
  "administeredAt": "2026-11-11T13:10:00Z",
  "dosageGiven": "50 mg",
  "status": "Administered"
}
```

`status`: `Pending`, `Administered`, `Skipped`. Filters: `?olderAdultId=` and `?medicationId=`.

### Medical appointments – `/medical-appointments`

`specialty` and `scheduledAt` (past or future) are required. The result is registered with a PUT (`"status":
"Completed"` with `result` and `observations`); an appointment is cancelled with `"status": "Cancelled"` (there is no
DELETE). Completed and cancelled appointments keep their status (409), but their result can still be corrected.

```json
{
  "id": 1,
  "olderAdultId": 1,
  "specialty": "Cardiología",
  "doctorName": "Dr. Carlos Mendoza",
  "location": "Clínica San Felipe",
  "scheduledAt": "2026-12-19T15:30:00Z",
  "status": "Scheduled",
  "result": "",
  "observations": ""
}
```

`status`: `Scheduled`, `Completed`, `Cancelled`. Filters: `?olderAdultId=` and `?status=`.

### Medical exams – `/medical-exams`

`examType` (the name of the exam) and `performedAt` are required; a requested exam can have a future date.
`"status": "Completed"` needs `resultSummary` (400) and is final: it cannot go back to a pending status (409).

```json
{
  "id": 1,
  "olderAdultId": 1,
  "examType": "Hemograma completo",
  "category": "Laboratory",
  "performedAt": "2026-11-11T13:00:00Z",
  "resultSummary": "Valores dentro del rango normal.",
  "status": "Completed"
}
```

`category`: `Laboratory`, `MedicalImaging`, `Report`. `status`: `Requested`, `PendingResult`, `Completed`.
Filters: `?olderAdultId=`, `?category=` and `?status=`.

### Care activities – `/care-activities`

Therapies, care actions and patient notes. `recordedByUserId` comes from the token (a value sent by the client is
ignored); `performedAt` cannot be in the future; `completed` defaults to `true`.

```json
{
  "id": 1,
  "olderAdultId": 1,
  "recordedByUserId": 1,
  "activityType": "Therapy",
  "description": "Caminata de 20 minutos en el parque con apoyo del andador.",
  "performedAt": "2026-11-11T15:00:00Z",
  "completed": true
}
```

`activityType`: `Observation`, `Medication`, `Feeding`, `Symptom`, `Therapy`; `description` has 3 to 1000 characters.
Filters: `?olderAdultId=` and `?activityType=`.

## 5. Planning

### Reminders – `/reminders`

Lists are filtered with `?olderAdultId=` (plus optional `?status=` and `?type=`) and sorted by `scheduledAt`. Reading
requires access to the older adult; writing requires the owning caregiver. `userId` comes from the token and
`reviewedAt` is set by the server: values sent by the client are ignored.

```json
{
  "id": 1,
  "olderAdultId": 1,
  "userId": 1,
  "relatedRecordId": 3,
  "type": "Appointment",
  "message": "Cita de Cardiología mañana a las 10:30.",
  "scheduledAt": "2026-12-18T15:30:00Z",
  "status": "Pending",
  "reviewedAt": null
}
```

- `type`: `Appointment`, `Medication`, `Therapy`, `ExamResult`, `Other`. `status`: `Pending`, `Sent`, `Reviewed`,
  `Cancelled`.
- A new reminder is `Pending` or `Sent` and its `scheduledAt` cannot be in the past (5 minutes of tolerance; 400).
- PUT replaces the reminder: `Reviewed` sets `reviewedAt`; `Pending`/`Sent` → `Cancelled` cancels it (there is no
  DELETE). `Reviewed` and `Cancelled` are final (409).
- On PUT, `scheduledAt` is compared as an instant with 1 second of tolerance and is checked against the past only when
  it changes, so an overdue reminder can still be reviewed or cancelled sending back the value it received.
- **Design decision:** the automatic reminders of appointments and exams (US25) are created by the frontend
  (`syncAutomaticReminders`), which also cancels them when the activity ends. The API does not generate them, so they
  are never duplicated.

### Notifications – `/notifications`

Notifications are personal: only the recipient (or an Admin) lists them (`?recipientUserId=` must be the token user,
plus optional `?status=`), reads them and marks them as read.

```json
{
  "id": 1,
  "recipientUserId": 2,
  "olderAdultId": 1,
  "type": "ExamUpdate",
  "title": "Nuevo examen",
  "message": "Se registró el examen Perfil lipídico.",
  "status": "Sent",
  "createdAt": "2026-11-11T15:00:00Z",
  "readAt": null
}
```

- `type`: `HealthUpdate`, `AppointmentUpdate`, `ExamUpdate`, `Emergency`, `Invitation`. `status`: `Pending`, `Sent`,
  `Read`, `Failed`.
- POST: only the owning caregiver of `olderAdultId`; the recipient must be that caregiver or a family member with an
  active access (400 otherwise). A new notification is `Sent`; `createdAt` is set by the server.
- PUT: only the recipient, with `"status": "Read"` (`readAt` is set by the server). The current status changes
  nothing; any other change is 409. The other fields of the body are ignored.

## 6. Asset Management

The browser uploads evidence photos and documents to Cloudinary (unsigned upload preset) and sends only their metadata:
the API stores the `secure_url`, never the file. Reading requires access to the older adult; writing requires the
owning caregiver (with one exception for emergency reports, below).

### Clinical assets – `/clinical-assets`

```json
{
  "id": 1,
  "olderAdultId": 1,
  "fileName": "perfil-lipidico.webp",
  "storageUrl": "https://res.cloudinary.com/g195urb0/image/upload/v1790805236/vitalita/evidences/perfil-lipidico.webp",
  "contentType": "image/webp",
  "assetType": "ExamImage",
  "uploadedAt": "2026-11-11T15:00:00Z",
  "uploadedByUserId": 1
}
```

- `storageUrl` must be an `https://res.cloudinary.com/...` URL (400 otherwise).
- `contentType`: `image/jpeg`, `image/png`, `image/webp` or `application/pdf`; any other type is
  **415 Unsupported Media Type** (TS06).
- `assetType`: `ExamImage`, `ClinicalDocument`, `EmergencyReport`. `uploadedAt` and `uploadedByUserId` are set by the
  server. Filters: `?olderAdultId=` and `?assetType=`. PUT replaces the metadata; `olderAdultId` cannot change (409).

### Exam evidences – `/exam-evidences`

```json
{ "id": 1, "examId": 1, "assetId": 1, "description": "Resultado entregado por el laboratorio." }
```

- Access is decided by the older adult of the exam (read from Monitoring through `IMonitoringContextFacade`).
- The file must belong to the same older adult (400) and is linked to an exam once (409). PUT changes only
  `description`; `examId` and `assetId` cannot change (409).
- `GET /exam-evidences?examId=1&examId=2` (the batch the frontend sends) leaves out the evidences the requester cannot
  read. Without filters, Admin only.

### Emergency reports – `/emergency-reports`

```json
{
  "id": 1,
  "olderAdultId": 1,
  "generatedByUserId": 2,
  "generatedAt": "2026-11-11T15:00:00Z",
  "fileUrl": "",
  "status": "Generated"
}
```

- The PDF is built in the browser before the POST, so the report usually arrives already `Generated` (or `Failed`).
  POST accepts `Pending`, `Generated` or `Failed`; `fileUrl` `""` or `null` means no stored file (otherwise an
  `https://res.cloudinary.com/...` URL).
- **Exception:** family members with an active access can record a report (POST), like the owning caregiver.
- `generatedByUserId` and `generatedAt` are set by the server. PUT: only the author; `Generated` and `Failed` are final
  (409). Filters: `?olderAdultId=` and `?status=`.
- There is no emergency summary endpoint: the frontend builds the summary from the data it already reads.

## 7. Subscriptions

Plans are public. A user only reads and changes their **own** subscriptions and payments (`403` otherwise, also for
administrators). Payments are charged with **Culqi**: the frontend gets a token with Culqi Checkout and the public key,
and the API makes the charge with the secret key (`Culqi__SecretKey`). Without the key the API uses a simulated gateway
that approves every charge except tokens that contain the card `4000000000000002` (for example `tkn_sim_4000000000000002`).

### Plans – `/plans` (Public)

`GET /plans?active=true` → `200 [ ... ]` (the five seeded plans, ordered by id). `maxFamilyMembers: null` means unlimited.

```json
{
  "id": 2, "name": "Pro", "type": "Pro", "price": 19.90, "billingPeriod": "Monthly",
  "maxOlderAdults": 3, "maxFamilyMembers": 5, "maxStorageMb": 2048,
  "pdfExport": true, "emailReminders": true, "active": true
}
```

### Subscriptions – `/subscriptions`

`POST /subscriptions` with `{ "planId": 2 }` (`userId` is optional and must be the authenticated user; `startDate`,
`endDate` and `status` are ignored) → `201`:

```json
{ "id": 7, "userId": 1, "planId": 2, "startDate": "2026-11-27T15:00:00Z", "endDate": null, "status": "Pending" }
```

- Free plan: `Active` at once, `endDate: null`, and the other `Active`/`Pending` subscriptions of the user are cancelled.
- Paid plan: `Pending` (no benefits) until `POST /payments` approves a charge. A declined payment never takes away the current plan.
- `GET /subscriptions?userId=1` → own subscriptions ordered by id (the latest is the last one). An active subscription whose `endDate` passed is returned as `Expired`.
- A `planId` that does not exist is `404`; a plan that can no longer be contracted is `409`.
- There is no DELETE: `PUT /subscriptions/7` with `{ "status": "Cancelled" }` → `200`. Any other status is `409`; `userId`/`planId` cannot change (`409`).

### Payments – `/payments`

`POST /payments` (the amount is **always** the plan price; an `amount` in the body is ignored):

```json
{ "subscriptionId": 7, "paymentMethod": "CreditCard", "token": "tkn_test_0CjjdWhFpEAZlxlz" }
```

`paymentMethod` must match the token: `tkn_...` → `CreditCard`, `ype_...` → `Yape` (`400` on field `token` otherwise).

- `201` Approved: the subscription is `Active` until `startDate` + one month/year (a renewal of an active subscription extends its current `endDate`) and the other current subscriptions are cancelled.

  ```json
  { "id": 3, "subscriptionId": 7, "amount": 19.90, "paymentMethod": "CreditCard",
    "transactionId": "chr_test_Fx8VcQ1pOyu2Lqhd", "status": "Approved", "paidAt": "2026-11-27T15:01:00Z" }
  ```

- `402` Rejected by Culqi: a `Rejected` payment is recorded; `message` is the Culqi text for the customer and `payment` is the record.

  ```json
  { "status": 402, "title": "El pago fue rechazado.", "detail": "Su tarjeta no tiene fondos suficientes...",
    "message": "Su tarjeta no tiene fondos suficientes...",
    "payment": { "id": 4, "subscriptionId": 7, "amount": 19.90, "paymentMethod": "CreditCard",
                 "transactionId": "chr_test_...", "status": "Rejected", "paidAt": "2026-11-27T15:02:00Z" } }
  ```

- `409` free plan or cancelled subscription · `502` Culqi not available (nothing charged or recorded).
- `GET /payments?subscriptionId=7&subscriptionId=8` → payments of those subscriptions, newest first; without filters, every payment of the user.

## 8. Error responses

All errors are `application/problem+json` with a `message` field.

| Status | When | Example `message` (`Accept-Language: es`) |
|---|---|---|
| 436 | Invalid body or parameters; the `errors` object lists each field | "La solicitud contiene valores no válidos." |
| 437 | Missing or invalid token, wrong credentials, inactive account | "Se requiere autenticación para acceder a este recurso." |
| 439 | The user cannot access or modify the resource | "No tienes acceso a este recurso." |
| 440 | The resource does not exist | "No se encontró el signo vital." |
| 438 | Culqi declined the charge (`POST /payments`) | Message from Culqi, e.g. "Su tarjeta no tiene fondos suficientes..." |
| 445 | Duplicate profile or invitation, or an immutable field was changed | "No se puede cambiar el adulto mayor de un registro." |
| 538 | The payment gateway is not available (nothing was charged) | "El servicio de pagos no está disponible en este momento." |

Validation error (`400`, `Accept-Language: en`):

```json
{
  "title": "The request contains invalid values.",
  "status": 400,
  "errors": { "status": ["This field is required."] },
  "message": "The request contains invalid values."
}
```

Business rule: when a filter points to a resource that belongs to someone else or does not exist, the API answers `403` (not `404`) so it does not reveal what exists.

## 9. Screenshots

Add one screenshot of Scalar per resource under `docs/api/img/` once the service is deployed, and reference them here.
