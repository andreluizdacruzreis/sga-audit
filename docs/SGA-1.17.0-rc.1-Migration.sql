-- SGA 1.17.0-rc.1 — Conhecimento e lições aprendidas
-- Execute integralmente no banco de homologação antes do deploy.
-- Se ocorrer erro: pare e execute ROLLBACK. Não registre apenas o histórico.
START TRANSACTION;

DO $SGA$
BEGIN
    IF to_regclass('public."__EFMigrationsHistory"') IS NULL THEN
        RAISE EXCEPTION 'Banco sem histórico do SGA. Aplique as migrations anteriores antes desta atualização.';
    END IF;
    IF NOT EXISTS (SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024000550_AddTicketSatisfaction') THEN
        RAISE EXCEPTION 'Pré-requisito ausente: aplique AddTicketSatisfaction (1.16.0-rc.1) antes desta atualização.';
    END IF;
END $SGA$;


DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024151709_AddKnowledgeAndLessons') THEN
    CREATE TABLE sga.knowledge_articles (
        "Id" uuid NOT NULL,
        "Code" character varying(40) NOT NULL,
        "Kind" character varying(20) NOT NULL,
        "DepartmentId" uuid NOT NULL,
        "SourceTicketId" uuid,
        "SourceIncidentId" uuid,
        "State" character varying(20) NOT NULL,
        "CurrentVersion" integer NOT NULL,
        "PublishedVersion" integer,
        "Revision" uuid NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "CreatedBy" text NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "UpdatedBy" text,
        CONSTRAINT "PK_knowledge_articles" PRIMARY KEY ("Id"),
        CONSTRAINT "CK_knowledge_kind" CHECK ("Kind" IN ('Article','Lesson')),
        CONSTRAINT "CK_knowledge_state" CHECK ("State" IN ('Draft','Review','Published','Archived')),
        CONSTRAINT "CK_knowledge_versions" CHECK ("CurrentVersion" >= 1 AND ("PublishedVersion" IS NULL OR "PublishedVersion" BETWEEN 1 AND "CurrentVersion")),
        CONSTRAINT "FK_knowledge_articles_departments_DepartmentId" FOREIGN KEY ("DepartmentId") REFERENCES sga.departments ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_knowledge_articles_security_incidents_SourceIncidentId" FOREIGN KEY ("SourceIncidentId") REFERENCES sga.security_incidents ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_knowledge_articles_service_tickets_SourceTicketId" FOREIGN KEY ("SourceTicketId") REFERENCES sga.service_tickets ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024151709_AddKnowledgeAndLessons') THEN
    CREATE TABLE sga.knowledge_versions (
        "Id" uuid NOT NULL,
        "ArticleId" uuid NOT NULL,
        "Number" integer NOT NULL,
        "Title" character varying(180) NOT NULL,
        "Problem" character varying(8000) NOT NULL,
        "Cause" character varying(4000) NOT NULL,
        "Solution" character varying(12000) NOT NULL,
        "Keywords" character varying(300) NOT NULL,
        "CategoryId" uuid,
        "Audience" character varying(20) NOT NULL,
        "ActionPlan" character varying(6000) NOT NULL,
        "VerificationPlan" character varying(3000) NOT NULL,
        "PrivacyStatus" character varying(20) NOT NULL,
        "PrivacyAssessment" character varying(3000) NOT NULL,
        "ActionOwnerId" uuid,
        "ActionDueDate" date,
        "ActionStatus" character varying(20) NOT NULL,
        "VerificationEvidence" character varying(3000) NOT NULL,
        "PublishedAt" timestamp with time zone,
        "PublishedBy" text,
        "CreatedAt" timestamp with time zone NOT NULL,
        "CreatedBy" text NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "UpdatedBy" text,
        CONSTRAINT "PK_knowledge_versions" PRIMARY KEY ("Id"),
        CONSTRAINT "CK_knowledge_action" CHECK ("ActionStatus" IN ('Pending','InProgress','Completed')),
        CONSTRAINT "CK_knowledge_audience" CHECK ("Audience" IN ('Internal','Department','Company')),
        CONSTRAINT "CK_knowledge_privacy" CHECK ("PrivacyStatus" IN ('NotAssessed','No','Yes')),
        CONSTRAINT "FK_knowledge_versions_knowledge_articles_ArticleId" FOREIGN KEY ("ArticleId") REFERENCES sga.knowledge_articles ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_knowledge_versions_ticket_categories_CategoryId" FOREIGN KEY ("CategoryId") REFERENCES sga.ticket_categories ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_knowledge_versions_users_ActionOwnerId" FOREIGN KEY ("ActionOwnerId") REFERENCES sga.users ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024151709_AddKnowledgeAndLessons') THEN
    CREATE TABLE sga.ticket_knowledge_links (
        "Id" uuid NOT NULL,
        "TicketId" uuid NOT NULL,
        "VersionId" uuid NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "CreatedBy" text NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "UpdatedBy" text,
        CONSTRAINT "PK_ticket_knowledge_links" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_ticket_knowledge_links_knowledge_versions_VersionId" FOREIGN KEY ("VersionId") REFERENCES sga.knowledge_versions ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_ticket_knowledge_links_service_tickets_TicketId" FOREIGN KEY ("TicketId") REFERENCES sga.service_tickets ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024151709_AddKnowledgeAndLessons') THEN
    CREATE UNIQUE INDEX "IX_knowledge_articles_Code" ON sga.knowledge_articles ("Code");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024151709_AddKnowledgeAndLessons') THEN
    CREATE INDEX "IX_knowledge_articles_DepartmentId" ON sga.knowledge_articles ("DepartmentId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024151709_AddKnowledgeAndLessons') THEN
    CREATE UNIQUE INDEX "IX_knowledge_articles_SourceIncidentId" ON sga.knowledge_articles ("SourceIncidentId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024151709_AddKnowledgeAndLessons') THEN
    CREATE UNIQUE INDEX "IX_knowledge_articles_SourceTicketId" ON sga.knowledge_articles ("SourceTicketId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024151709_AddKnowledgeAndLessons') THEN
    CREATE INDEX "IX_knowledge_versions_ActionOwnerId" ON sga.knowledge_versions ("ActionOwnerId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024151709_AddKnowledgeAndLessons') THEN
    CREATE UNIQUE INDEX "IX_knowledge_versions_ArticleId_Number" ON sga.knowledge_versions ("ArticleId", "Number");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024151709_AddKnowledgeAndLessons') THEN
    CREATE INDEX "IX_knowledge_versions_CategoryId" ON sga.knowledge_versions ("CategoryId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024151709_AddKnowledgeAndLessons') THEN
    CREATE UNIQUE INDEX "IX_ticket_knowledge_links_TicketId_VersionId" ON sga.ticket_knowledge_links ("TicketId", "VersionId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024151709_AddKnowledgeAndLessons') THEN
    CREATE INDEX "IX_ticket_knowledge_links_VersionId" ON sga.ticket_knowledge_links ("VersionId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261024151709_AddKnowledgeAndLessons') THEN
    INSERT INTO public."__EFMigrationsHistory" ("MigrationId", "ProductVersion")
    VALUES ('20261024151709_AddKnowledgeAndLessons', '10.0.12');
    END IF;
END $EF$;
COMMIT;

