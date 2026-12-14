using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace JP.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class SeedCourses : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "app_users",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    email = table.Column<string>(type: "nvarchar(320)", maxLength: 320, nullable: false),
                    display_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    timezone = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false, defaultValue: "UTC"),
                    created_at = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false, defaultValueSql: "SYSDATETIMEOFFSET()"),
                    last_login_at = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    deleted_at = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    user_name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    normalized_user_name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    normalized_email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    email_confirmed = table.Column<bool>(type: "bit", nullable: false),
                    password_hash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    security_stamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    concurrency_stamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    phone_number = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    phone_number_confirmed = table.Column<bool>(type: "bit", nullable: false),
                    two_factor_enabled = table.Column<bool>(type: "bit", nullable: false),
                    lockout_end = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    lockout_enabled = table.Column<bool>(type: "bit", nullable: false),
                    access_failed_count = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_app_users", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    normalized_name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    concurrency_stamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_asp_net_roles", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "companies",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    name = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    normalized_name = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    domain = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    website = table.Column<string>(type: "nvarchar(2048)", maxLength: 2048, nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false, defaultValueSql: "SYSDATETIMEOFFSET()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_companies", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "form_templates",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    domain = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    platform = table.Column<string>(type: "nvarchar(64)", nullable: false),
                    version = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    mapping = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    is_enabled = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    success_count = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    failure_count = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    updated_at = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false, defaultValueSql: "SYSDATETIMEOFFSET()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_form_templates", x => x.id);
                    table.CheckConstraint("ck_form_templates_platform", "platform IN ('greenhouse', 'lever', 'workable', 'custom')");
                });

            migrationBuilder.CreateTable(
                name: "answer_bank",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    user_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    question_key = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    question_text = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    answer_text = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    category = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    updated_at = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false, defaultValueSql: "SYSDATETIMEOFFSET()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_answer_bank", x => x.id);
                    table.ForeignKey(
                        name: "fk_answer_bank_app_users_user_id",
                        column: x => x.user_id,
                        principalTable: "app_users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    user_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    claim_type = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    claim_value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_asp_net_user_claims", x => x.id);
                    table.ForeignKey(
                        name: "fk_asp_net_user_claims_asp_net_users_user_id",
                        column: x => x.user_id,
                        principalTable: "app_users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    login_provider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    provider_key = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    provider_display_name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    user_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_asp_net_user_logins", x => new { x.login_provider, x.provider_key });
                    table.ForeignKey(
                        name: "fk_asp_net_user_logins_asp_net_users_user_id",
                        column: x => x.user_id,
                        principalTable: "app_users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    user_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    login_provider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_asp_net_user_tokens", x => new { x.user_id, x.login_provider, x.name });
                    table.ForeignKey(
                        name: "fk_asp_net_user_tokens_asp_net_users_user_id",
                        column: x => x.user_id,
                        principalTable: "app_users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "audit_log",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    user_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    actor = table.Column<string>(type: "nvarchar(64)", nullable: false),
                    action = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    entity_type = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    entity_id = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    payload = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ip = table.Column<string>(type: "nvarchar(45)", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false, defaultValueSql: "SYSDATETIMEOFFSET()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_audit_log", x => x.id);
                    table.CheckConstraint("ck_audit_log_actor", "actor IN ('user', 'system', 'admin')");
                    table.ForeignKey(
                        name: "fk_audit_log_app_users_user_id",
                        column: x => x.user_id,
                        principalTable: "app_users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                },
                comment: "Append-only audit trail. Partition by month once it grows.");

            migrationBuilder.CreateTable(
                name: "connected_accounts",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    user_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    provider = table.Column<string>(type: "nvarchar(64)", nullable: false),
                    provider_account_id = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    email_address = table.Column<string>(type: "nvarchar(320)", maxLength: 320, nullable: false),
                    scopes = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    access_token_enc = table.Column<byte[]>(type: "varbinary(max)", nullable: false, comment: "Encrypted OAuth access token protected via ASP.NET Core Data Protection."),
                    refresh_token_enc = table.Column<byte[]>(type: "varbinary(max)", nullable: true, comment: "Encrypted OAuth refresh token protected via ASP.NET Core Data Protection."),
                    token_expires_at = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    status = table.Column<string>(type: "nvarchar(64)", nullable: false, defaultValue: "active"),
                    sync_cursor = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    watch_expires_at = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    last_sync_at = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    last_error = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false, defaultValueSql: "SYSDATETIMEOFFSET()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_connected_accounts", x => x.id);
                    table.CheckConstraint("ck_connected_accounts_provider", "provider IN ('google', 'microsoft')");
                    table.CheckConstraint("ck_connected_accounts_status", "status IN ('active', 'revoked', 'error')");
                    table.ForeignKey(
                        name: "fk_connected_accounts_app_users_user_id",
                        column: x => x.user_id,
                        principalTable: "app_users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "documents",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    user_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    kind = table.Column<string>(type: "nvarchar(64)", nullable: false),
                    label = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    tags = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    file_name = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    content_type = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    size_bytes = table.Column<long>(type: "bigint", nullable: false),
                    sha256 = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    storage_key = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: false),
                    is_default = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    version = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    created_at = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false, defaultValueSql: "SYSDATETIMEOFFSET()"),
                    deleted_at = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_documents", x => x.id);
                    table.CheckConstraint("ck_documents_kind", "kind IN ('cv', 'cover_letter', 'transcript', 'certificate', 'other')");
                    table.ForeignKey(
                        name: "fk_documents_app_users_user_id",
                        column: x => x.user_id,
                        principalTable: "app_users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "job_sources",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    user_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    kind = table.Column<string>(type: "nvarchar(64)", nullable: false),
                    name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    config = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    schedule_cron = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    is_enabled = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    last_run_at = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    last_status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    last_error = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_job_sources", x => x.id);
                    table.CheckConstraint("ck_job_sources_kind", "kind IN ('rss', 'api', 'career_page', 'manual_url', 'email_forward')");
                    table.ForeignKey(
                        name: "fk_job_sources_app_users_user_id",
                        column: x => x.user_id,
                        principalTable: "app_users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "notification_channels",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    user_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    channel = table.Column<string>(type: "nvarchar(64)", nullable: false),
                    endpoint_enc = table.Column<byte[]>(type: "varbinary(max)", nullable: true, comment: "Encrypted push endpoint, chat id, or phone number protected via ASP.NET Core Data Protection."),
                    is_enabled = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    verified_at = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_notification_channels", x => x.id);
                    table.CheckConstraint("ck_notification_channels_channel", "channel IN ('in_app', 'web_push', 'email', 'telegram', 'sms')");
                    table.ForeignKey(
                        name: "fk_notification_channels_app_users_user_id",
                        column: x => x.user_id,
                        principalTable: "app_users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "notification_preferences",
                columns: table => new
                {
                    user_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    type = table.Column<string>(type: "nvarchar(64)", nullable: false),
                    channel = table.Column<string>(type: "nvarchar(64)", nullable: false),
                    mode = table.Column<string>(type: "nvarchar(64)", nullable: false, defaultValue: "immediate")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_notification_preferences", x => new { x.user_id, x.type, x.channel });
                    table.CheckConstraint("ck_notification_preferences_channel", "channel IN ('in_app', 'web_push', 'email', 'telegram', 'sms')");
                    table.CheckConstraint("ck_notification_preferences_mode", "mode IN ('immediate', 'digest', 'off')");
                    table.CheckConstraint("ck_notification_preferences_type", "type IN ('reply_received', 'interview_invite', 'call_scheduled', 'call_reminder', 'assessment', 'offer', 'rejection', 'needs_approval', 'needs_user_action', 'followup_due', 'digest', 'system_alert')");
                    table.ForeignKey(
                        name: "fk_notification_preferences_app_users_user_id",
                        column: x => x.user_id,
                        principalTable: "app_users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "profile_education",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    user_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    institution = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    degree = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    field_of_study = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    start_date = table.Column<DateOnly>(type: "date", nullable: true),
                    end_date = table.Column<DateOnly>(type: "date", nullable: true),
                    grade = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    description = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_profile_education", x => x.id);
                    table.ForeignKey(
                        name: "fk_profile_education_app_users_user_id",
                        column: x => x.user_id,
                        principalTable: "app_users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "profile_experience",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    user_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    company = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    start_date = table.Column<DateOnly>(type: "date", nullable: true),
                    end_date = table.Column<DateOnly>(type: "date", nullable: true),
                    is_current = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    description = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_profile_experience", x => x.id);
                    table.ForeignKey(
                        name: "fk_profile_experience_app_users_user_id",
                        column: x => x.user_id,
                        principalTable: "app_users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "profile_projects",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    user_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    url = table.Column<string>(type: "nvarchar(2048)", maxLength: 2048, nullable: true),
                    description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    technologies = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_profile_projects", x => x.id);
                    table.ForeignKey(
                        name: "fk_profile_projects_app_users_user_id",
                        column: x => x.user_id,
                        principalTable: "app_users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "profile_skills",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    user_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    name = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    category = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    level = table.Column<short>(type: "smallint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_profile_skills", x => x.id);
                    table.ForeignKey(
                        name: "fk_profile_skills_app_users_user_id",
                        column: x => x.user_id,
                        principalTable: "app_users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "profiles",
                columns: table => new
                {
                    user_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    full_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    phone = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    city = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: true),
                    country = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: true),
                    headline = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    summary = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    links = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    work_authorization = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    updated_at = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false, defaultValueSql: "SYSDATETIMEOFFSET()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_profiles", x => x.user_id);
                    table.ForeignKey(
                        name: "fk_profiles_app_users_user_id",
                        column: x => x.user_id,
                        principalTable: "app_users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "search_profiles",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    user_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    keywords = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    job_types = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    locations = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    remote_only = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    min_experience_years = table.Column<int>(type: "int", nullable: true),
                    max_experience_years = table.Column<int>(type: "int", nullable: true),
                    is_active = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    created_at = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false, defaultValueSql: "SYSDATETIMEOFFSET()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_search_profiles", x => x.id);
                    table.ForeignKey(
                        name: "fk_search_profiles_app_users_user_id",
                        column: x => x.user_id,
                        principalTable: "app_users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "usage_counters",
                columns: table => new
                {
                    user_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    day = table.Column<DateOnly>(type: "date", nullable: false),
                    emails_sent = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    forms_submitted = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    llm_tokens = table.Column<long>(type: "bigint", nullable: false, defaultValue: 0L)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_usage_counters", x => new { x.user_id, x.day });
                    table.ForeignKey(
                        name: "fk_usage_counters_app_users_user_id",
                        column: x => x.user_id,
                        principalTable: "app_users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "user_settings",
                columns: table => new
                {
                    user_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    automation_paused = table.Column<bool>(type: "bit", nullable: false, defaultValue: false, comment: "Global kill switch (FR-10.1). Workers read it before every send or submit."),
                    default_mode = table.Column<string>(type: "nvarchar(64)", nullable: false, defaultValue: "review"),
                    daily_email_cap = table.Column<int>(type: "int", nullable: false, defaultValue: 20),
                    min_send_gap_seconds = table.Column<int>(type: "int", nullable: false, defaultValue: 120),
                    quiet_hours_start = table.Column<TimeOnly>(type: "time", nullable: true),
                    quiet_hours_end = table.Column<TimeOnly>(type: "time", nullable: true),
                    digest_frequency = table.Column<string>(type: "nvarchar(64)", nullable: false, defaultValue: "daily"),
                    snippet_retention_days = table.Column<int>(type: "int", nullable: false, defaultValue: 90),
                    store_full_bodies = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    updated_at = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false, defaultValueSql: "SYSDATETIMEOFFSET()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_user_settings", x => x.user_id);
                    table.CheckConstraint("ck_user_settings_default_mode", "default_mode IN ('review', 'auto')");
                    table.CheckConstraint("ck_user_settings_digest_frequency", "digest_frequency IN ('off', 'daily', 'weekly')");
                    table.ForeignKey(
                        name: "fk_user_settings_app_users_user_id",
                        column: x => x.user_id,
                        principalTable: "app_users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    role_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    claim_type = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    claim_value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_asp_net_role_claims", x => x.id);
                    table.ForeignKey(
                        name: "fk_asp_net_role_claims_asp_net_roles_role_id",
                        column: x => x.role_id,
                        principalTable: "AspNetRoles",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    user_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    role_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_asp_net_user_roles", x => new { x.user_id, x.role_id });
                    table.ForeignKey(
                        name: "fk_asp_net_user_roles_asp_net_roles_role_id",
                        column: x => x.role_id,
                        principalTable: "AspNetRoles",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_asp_net_user_roles_asp_net_users_user_id",
                        column: x => x.user_id,
                        principalTable: "app_users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "company_blocklist",
                columns: table => new
                {
                    user_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    company_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    reason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false, defaultValueSql: "SYSDATETIMEOFFSET()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_company_blocklist", x => new { x.user_id, x.company_id });
                    table.ForeignKey(
                        name: "fk_company_blocklist_app_users_user_id",
                        column: x => x.user_id,
                        principalTable: "app_users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_company_blocklist_companies_company_id",
                        column: x => x.company_id,
                        principalTable: "companies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "contacts",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    user_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    company_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    email = table.Column<string>(type: "nvarchar(320)", maxLength: 320, nullable: true),
                    phone = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    job_title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    source = table.Column<string>(type: "nvarchar(64)", nullable: false, defaultValue: "manual")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_contacts", x => x.id);
                    table.CheckConstraint("ck_contacts_source", "source IN ('posting', 'email', 'manual')");
                    table.ForeignKey(
                        name: "fk_contacts_app_users_user_id",
                        column: x => x.user_id,
                        principalTable: "app_users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_contacts_companies_company_id",
                        column: x => x.company_id,
                        principalTable: "companies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "import_jobs",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    user_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    connected_account_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    kind = table.Column<string>(type: "nvarchar(64)", nullable: false, defaultValue: "mailbox_history"),
                    range_from = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    range_to = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    status = table.Column<string>(type: "nvarchar(64)", nullable: false, defaultValue: "queued"),
                    progress = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    found_count = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    error = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false, defaultValueSql: "SYSDATETIMEOFFSET()"),
                    finished_at = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_import_jobs", x => x.id);
                    table.CheckConstraint("ck_import_jobs_kind", "kind IN ('mailbox_history')");
                    table.CheckConstraint("ck_import_jobs_progress", "progress >= 0 AND progress <= 100");
                    table.CheckConstraint("ck_import_jobs_status", "status IN ('queued', 'running', 'done', 'failed')");
                    table.ForeignKey(
                        name: "fk_import_jobs_app_users_user_id",
                        column: x => x.user_id,
                        principalTable: "app_users",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_import_jobs_connected_accounts_connected_account_id",
                        column: x => x.connected_account_id,
                        principalTable: "connected_accounts",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "automation_rules",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    user_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    is_active = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    mode = table.Column<string>(type: "nvarchar(64)", nullable: false, defaultValue: "review"),
                    min_match_score = table.Column<short>(type: "smallint", nullable: true),
                    allowed_methods = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    daily_cap = table.Column<int>(type: "int", nullable: true),
                    default_cv_document_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    template_key = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    row_version = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false, defaultValueSql: "SYSDATETIMEOFFSET()"),
                    updated_at = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false, defaultValueSql: "SYSDATETIMEOFFSET()"),
                    conditions = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_automation_rules", x => x.id);
                    table.CheckConstraint("ck_automation_rules_min_match_score", "min_match_score IS NULL OR (min_match_score >= 0 AND min_match_score <= 100)");
                    table.CheckConstraint("ck_automation_rules_mode", "mode IN ('review', 'auto')");
                    table.ForeignKey(
                        name: "fk_automation_rules_app_users_user_id",
                        column: x => x.user_id,
                        principalTable: "app_users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_automation_rules_documents_default_cv_document_id",
                        column: x => x.default_cv_document_id,
                        principalTable: "documents",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "job_postings",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    user_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    source_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    company_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    title = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    location = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    is_remote = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    job_type = table.Column<string>(type: "nvarchar(64)", nullable: false, defaultValue: "job"),
                    description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    url = table.Column<string>(type: "nvarchar(2048)", maxLength: 2048, nullable: true),
                    application_method = table.Column<string>(type: "nvarchar(64)", nullable: false, defaultValue: "unknown"),
                    application_email = table.Column<string>(type: "nvarchar(320)", maxLength: 320, nullable: true),
                    application_url = table.Column<string>(type: "nvarchar(2048)", maxLength: 2048, nullable: true),
                    deadline = table.Column<DateOnly>(type: "date", nullable: true),
                    posted_at = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    state = table.Column<string>(type: "nvarchar(64)", nullable: false, defaultValue: "new"),
                    match_score = table.Column<short>(type: "smallint", nullable: true),
                    dedupe_hash = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    raw = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false, defaultValueSql: "SYSDATETIMEOFFSET()"),
                    match_explanation = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_job_postings", x => x.id);
                    table.CheckConstraint("ck_job_postings_application_method", "application_method IN ('email', 'web_form', 'external_portal', 'unknown')");
                    table.CheckConstraint("ck_job_postings_job_type", "job_type IN ('job', 'internship', 'contract', 'part_time')");
                    table.CheckConstraint("ck_job_postings_match_score", "match_score IS NULL OR (match_score >= 0 AND match_score <= 100)");
                    table.CheckConstraint("ck_job_postings_state", "state IN ('new', 'saved', 'dismissed', 'applied', 'expired')");
                    table.ForeignKey(
                        name: "fk_job_postings_app_users_user_id",
                        column: x => x.user_id,
                        principalTable: "app_users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_job_postings_companies_company_id",
                        column: x => x.company_id,
                        principalTable: "companies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_job_postings_job_sources_source_id",
                        column: x => x.source_id,
                        principalTable: "job_sources",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "applications",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    user_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    posting_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    company_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    role_title = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    method = table.Column<string>(type: "nvarchar(64)", nullable: false),
                    status = table.Column<string>(type: "nvarchar(64)", nullable: false, defaultValue: "draft"),
                    source = table.Column<string>(type: "nvarchar(64)", nullable: false, defaultValue: "system"),
                    mode_used = table.Column<string>(type: "nvarchar(64)", nullable: false, defaultValue: "review"),
                    rule_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    cv_document_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    contact_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    applied_at = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    last_activity_at = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false, defaultValueSql: "SYSDATETIMEOFFSET()"),
                    idempotency_key = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    row_version = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false, defaultValueSql: "SYSDATETIMEOFFSET()"),
                    updated_at = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false, defaultValueSql: "SYSDATETIMEOFFSET()"),
                    deleted_at = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_applications", x => x.id);
                    table.CheckConstraint("ck_applications_method", "method IN ('email', 'web_form', 'external_portal', 'manual')");
                    table.CheckConstraint("ck_applications_mode_used", "mode_used IN ('review', 'auto', 'manual')");
                    table.CheckConstraint("ck_applications_source", "source IN ('system', 'manual', 'mailbox_import')");
                    table.CheckConstraint("ck_applications_status", "status IN ('draft', 'needs_approval', 'needs_user_action', 'applied', 'acknowledged', 'under_review', 'interview_scheduled', 'interviewed', 'offer', 'rejected', 'withdrawn', 'no_response')");
                    table.ForeignKey(
                        name: "fk_applications_app_users_user_id",
                        column: x => x.user_id,
                        principalTable: "app_users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_applications_automation_rules_rule_id",
                        column: x => x.rule_id,
                        principalTable: "automation_rules",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_applications_companies_company_id",
                        column: x => x.company_id,
                        principalTable: "companies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_applications_contacts_contact_id",
                        column: x => x.contact_id,
                        principalTable: "contacts",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_applications_documents_cv_document_id",
                        column: x => x.cv_document_id,
                        principalTable: "documents",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_applications_job_postings_posting_id",
                        column: x => x.posting_id,
                        principalTable: "job_postings",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "application_drafts",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    user_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    application_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    kind = table.Column<string>(type: "nvarchar(64)", nullable: false),
                    to_addresses = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    subject = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    body = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    attachment_document_ids = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    status = table.Column<string>(type: "nvarchar(64)", nullable: false, defaultValue: "draft"),
                    model = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    prompt_version = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    approved_at = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    sent_at = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    provider_message_id = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    error = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    row_version = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false, defaultValueSql: "SYSDATETIMEOFFSET()"),
                    flags = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    grounding = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_application_drafts", x => x.id);
                    table.CheckConstraint("ck_application_drafts_kind", "kind IN ('email', 'form_answers', 'followup_email')");
                    table.CheckConstraint("ck_application_drafts_status", "status IN ('draft', 'needs_approval', 'approved', 'sending', 'sent', 'failed', 'rejected')");
                    table.ForeignKey(
                        name: "fk_application_drafts_app_users_user_id",
                        column: x => x.user_id,
                        principalTable: "app_users",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_application_drafts_applications_application_id",
                        column: x => x.application_id,
                        principalTable: "applications",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "application_events",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    user_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    application_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    type = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    actor = table.Column<string>(type: "nvarchar(64)", nullable: false),
                    from_status = table.Column<string>(type: "nvarchar(64)", nullable: true),
                    to_status = table.Column<string>(type: "nvarchar(64)", nullable: true),
                    payload = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    occurred_at = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false, defaultValueSql: "SYSDATETIMEOFFSET()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_application_events", x => x.id);
                    table.CheckConstraint("ck_application_events_actor", "actor IN ('user', 'system', 'mail_monitor')");
                    table.CheckConstraint("ck_application_events_from_status", "from_status IS NULL OR from_status IN ('draft', 'needs_approval', 'needs_user_action', 'applied', 'acknowledged', 'under_review', 'interview_scheduled', 'interviewed', 'offer', 'rejected', 'withdrawn', 'no_response')");
                    table.CheckConstraint("ck_application_events_to_status", "to_status IS NULL OR to_status IN ('draft', 'needs_approval', 'needs_user_action', 'applied', 'acknowledged', 'under_review', 'interview_scheduled', 'interviewed', 'offer', 'rejected', 'withdrawn', 'no_response')");
                    table.ForeignKey(
                        name: "fk_application_events_app_users_user_id",
                        column: x => x.user_id,
                        principalTable: "app_users",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_application_events_applications_application_id",
                        column: x => x.application_id,
                        principalTable: "applications",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                },
                comment: "Append-only table recording application timeline events and status transitions.");

            migrationBuilder.CreateTable(
                name: "email_threads",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    user_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    connected_account_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    provider_thread_id = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    application_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    subject = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    last_message_at = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false, defaultValueSql: "SYSDATETIMEOFFSET()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_email_threads", x => x.id);
                    table.ForeignKey(
                        name: "fk_email_threads_app_users_user_id",
                        column: x => x.user_id,
                        principalTable: "app_users",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_email_threads_applications_application_id",
                        column: x => x.application_id,
                        principalTable: "applications",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_email_threads_connected_accounts_connected_account_id",
                        column: x => x.connected_account_id,
                        principalTable: "connected_accounts",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "form_runs",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    user_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    application_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    url = table.Column<string>(type: "nvarchar(2048)", maxLength: 2048, nullable: false),
                    status = table.Column<string>(type: "nvarchar(64)", nullable: false, defaultValue: "queued"),
                    needs_action_reason = table.Column<string>(type: "nvarchar(64)", nullable: true),
                    template_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    worker_id = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    started_at = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    finished_at = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    confirmation_storage_key = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true),
                    confirmation_text = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    error_code = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    error_detail = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_form_runs", x => x.id);
                    table.CheckConstraint("ck_form_runs_needs_action_reason", "needs_action_reason IS NULL OR needs_action_reason IN ('captcha', 'login', 'mfa', 'unsupported_widget', 'other')");
                    table.CheckConstraint("ck_form_runs_status", "status IN ('queued', 'running', 'awaiting_approval', 'submitting', 'submitted', 'needs_user_action', 'failed')");
                    table.ForeignKey(
                        name: "fk_form_runs_app_users_user_id",
                        column: x => x.user_id,
                        principalTable: "app_users",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_form_runs_applications_application_id",
                        column: x => x.application_id,
                        principalTable: "applications",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_form_runs_form_templates_template_id",
                        column: x => x.template_id,
                        principalTable: "form_templates",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "email_messages",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    user_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    thread_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    connected_account_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    provider_message_id = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    direction = table.Column<string>(type: "nvarchar(64)", nullable: false),
                    from_address = table.Column<string>(type: "nvarchar(320)", maxLength: 320, nullable: false),
                    to_addresses = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    subject = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    snippet = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    received_at = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    classification = table.Column<string>(type: "nvarchar(64)", nullable: true),
                    classification_confidence = table.Column<decimal>(type: "numeric(4,3)", precision: 4, scale: 3, nullable: true),
                    match_status = table.Column<string>(type: "nvarchar(64)", nullable: false, defaultValue: "unmatched"),
                    match_confidence = table.Column<decimal>(type: "numeric(4,3)", precision: 4, scale: 3, nullable: true),
                    body_storage_key = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true),
                    processed_at = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false, defaultValueSql: "SYSDATETIMEOFFSET()"),
                    extracted = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_email_messages", x => x.id);
                    table.CheckConstraint("ck_email_messages_classification", "classification IS NULL OR classification IN ('confirmation', 'acknowledgment', 'info_request', 'assessment_invite', 'interview_invite', 'call_request', 'offer', 'rejection', 'other_job_related', 'irrelevant')");
                    table.CheckConstraint("ck_email_messages_direction", "direction IN ('inbound', 'outbound')");
                    table.CheckConstraint("ck_email_messages_match_status", "match_status IN ('matched', 'ambiguous', 'unmatched', 'ignored')");
                    table.ForeignKey(
                        name: "fk_email_messages_app_users_user_id",
                        column: x => x.user_id,
                        principalTable: "app_users",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_email_messages_connected_accounts_connected_account_id",
                        column: x => x.connected_account_id,
                        principalTable: "connected_accounts",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_email_messages_email_threads_thread_id",
                        column: x => x.thread_id,
                        principalTable: "email_threads",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "form_run_steps",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    form_run_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    step_no = table.Column<int>(type: "int", nullable: false),
                    page_url = table.Column<string>(type: "nvarchar(2048)", maxLength: 2048, nullable: false),
                    screenshot_storage_key = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true),
                    status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    error = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    fields = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_form_run_steps", x => x.id);
                    table.ForeignKey(
                        name: "fk_form_run_steps_form_runs_form_run_id",
                        column: x => x.form_run_id,
                        principalTable: "form_runs",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "email_match_candidates",
                columns: table => new
                {
                    message_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    application_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    score = table.Column<decimal>(type: "numeric(4,3)", precision: 4, scale: 3, nullable: false),
                    reason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_email_match_candidates", x => new { x.message_id, x.application_id });
                    table.ForeignKey(
                        name: "fk_email_match_candidates_applications_application_id",
                        column: x => x.application_id,
                        principalTable: "applications",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_email_match_candidates_email_messages_message_id",
                        column: x => x.message_id,
                        principalTable: "email_messages",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "interviews",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    user_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    application_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    kind = table.Column<string>(type: "nvarchar(64)", nullable: false),
                    status = table.Column<string>(type: "nvarchar(64)", nullable: false, defaultValue: "proposed"),
                    scheduled_at = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    timezone = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false, defaultValue: "UTC"),
                    duration_minutes = table.Column<int>(type: "int", nullable: true),
                    join_url = table.Column<string>(type: "nvarchar(2048)", maxLength: 2048, nullable: true),
                    phone_number = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    location = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    source_message_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    calendar_event_id = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false, defaultValueSql: "SYSDATETIMEOFFSET()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_interviews", x => x.id);
                    table.CheckConstraint("ck_interviews_kind", "kind IN ('phone', 'video', 'onsite', 'assessment')");
                    table.CheckConstraint("ck_interviews_status", "status IN ('proposed', 'confirmed', 'done', 'cancelled')");
                    table.ForeignKey(
                        name: "fk_interviews_app_users_user_id",
                        column: x => x.user_id,
                        principalTable: "app_users",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_interviews_applications_application_id",
                        column: x => x.application_id,
                        principalTable: "applications",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_interviews_email_messages_source_message_id",
                        column: x => x.source_message_id,
                        principalTable: "email_messages",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "notifications",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    user_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    type = table.Column<string>(type: "nvarchar(64)", nullable: false),
                    priority = table.Column<short>(type: "smallint", nullable: false, defaultValue: (short)2),
                    application_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    message_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    interview_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    title = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    body = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    payload = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    dedupe_key = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false, defaultValueSql: "SYSDATETIMEOFFSET()"),
                    read_at = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_notifications", x => x.id);
                    table.CheckConstraint("ck_notifications_priority", "priority >= 1 AND priority <= 3");
                    table.CheckConstraint("ck_notifications_type", "type IN ('reply_received', 'interview_invite', 'call_scheduled', 'call_reminder', 'assessment', 'offer', 'rejection', 'needs_approval', 'needs_user_action', 'followup_due', 'digest', 'system_alert')");
                    table.ForeignKey(
                        name: "fk_notifications_app_users_user_id",
                        column: x => x.user_id,
                        principalTable: "app_users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_notifications_applications_application_id",
                        column: x => x.application_id,
                        principalTable: "applications",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_notifications_email_messages_message_id",
                        column: x => x.message_id,
                        principalTable: "email_messages",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_notifications_interviews_interview_id",
                        column: x => x.interview_id,
                        principalTable: "interviews",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "reminders",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    user_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    application_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    interview_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    kind = table.Column<string>(type: "nvarchar(64)", nullable: false),
                    due_at = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    state = table.Column<string>(type: "nvarchar(64)", nullable: false, defaultValue: "pending"),
                    payload = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    fired_at = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false, defaultValueSql: "SYSDATETIMEOFFSET()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_reminders", x => x.id);
                    table.CheckConstraint("ck_reminders_kind", "kind IN ('followup', 'deadline', 'interview_30m', 'interview_5m', 'custom')");
                    table.CheckConstraint("ck_reminders_state", "state IN ('pending', 'fired', 'cancelled')");
                    table.ForeignKey(
                        name: "fk_reminders_app_users_user_id",
                        column: x => x.user_id,
                        principalTable: "app_users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_reminders_applications_application_id",
                        column: x => x.application_id,
                        principalTable: "applications",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_reminders_interviews_interview_id",
                        column: x => x.interview_id,
                        principalTable: "interviews",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "notification_deliveries",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    notification_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    channel = table.Column<string>(type: "nvarchar(64)", nullable: false),
                    status = table.Column<string>(type: "nvarchar(64)", nullable: false, defaultValue: "pending"),
                    attempts = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    next_attempt_at = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    sent_at = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    last_error = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_notification_deliveries", x => x.id);
                    table.CheckConstraint("ck_notification_deliveries_channel", "channel IN ('in_app', 'web_push', 'email', 'telegram', 'sms')");
                    table.CheckConstraint("ck_notification_deliveries_status", "status IN ('pending', 'sent', 'failed', 'suppressed')");
                    table.ForeignKey(
                        name: "fk_notification_deliveries_notifications_notification_id",
                        column: x => x.notification_id,
                        principalTable: "notifications",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "uq_answer_bank_user_id_question_key",
                table: "answer_bank",
                columns: new[] { "user_id", "question_key" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "app_users",
                column: "normalized_email");

            migrationBuilder.CreateIndex(
                name: "uq_app_users_email",
                table: "app_users",
                column: "email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "app_users",
                column: "normalized_user_name",
                unique: true,
                filter: "[normalized_user_name] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "ix_application_drafts_user_id_status",
                table: "application_drafts",
                columns: new[] { "user_id", "status" });

            migrationBuilder.CreateIndex(
                name: "uq_application_drafts_application_id_kind_sent",
                table: "application_drafts",
                columns: new[] { "application_id", "kind" },
                unique: true,
                filter: "status = 'sent'");

            migrationBuilder.CreateIndex(
                name: "ix_application_events_application_id_occurred_at",
                table: "application_events",
                columns: new[] { "application_id", "occurred_at" });

            migrationBuilder.CreateIndex(
                name: "ix_application_events_user_id",
                table: "application_events",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "ix_applications_company_id",
                table: "applications",
                column: "company_id");

            migrationBuilder.CreateIndex(
                name: "ix_applications_contact_id",
                table: "applications",
                column: "contact_id");

            migrationBuilder.CreateIndex(
                name: "ix_applications_cv_document_id",
                table: "applications",
                column: "cv_document_id");

            migrationBuilder.CreateIndex(
                name: "ix_applications_posting_id",
                table: "applications",
                column: "posting_id",
                unique: true,
                filter: "[posting_id] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "ix_applications_rule_id",
                table: "applications",
                column: "rule_id");

            migrationBuilder.CreateIndex(
                name: "ix_applications_user_id_applied_at",
                table: "applications",
                columns: new[] { "user_id", "applied_at" },
                descending: new[] { false, true });

            migrationBuilder.CreateIndex(
                name: "ix_applications_user_id_company_id",
                table: "applications",
                columns: new[] { "user_id", "company_id" });

            migrationBuilder.CreateIndex(
                name: "ix_applications_user_id_status_last_activity_at",
                table: "applications",
                columns: new[] { "user_id", "status", "last_activity_at" },
                descending: new[] { false, false, true });

            migrationBuilder.CreateIndex(
                name: "uq_applications_idempotency_key",
                table: "applications",
                column: "idempotency_key",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "uq_applications_user_id_posting_id",
                table: "applications",
                columns: new[] { "user_id", "posting_id" },
                unique: true,
                filter: "posting_id IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "ix_asp_net_role_claims_role_id",
                table: "AspNetRoleClaims",
                column: "role_id");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "normalized_name",
                unique: true,
                filter: "[normalized_name] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "ix_asp_net_user_claims_user_id",
                table: "AspNetUserClaims",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "ix_asp_net_user_logins_user_id",
                table: "AspNetUserLogins",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "ix_asp_net_user_roles_role_id",
                table: "AspNetUserRoles",
                column: "role_id");

            migrationBuilder.CreateIndex(
                name: "ix_audit_log_entity_type_entity_id",
                table: "audit_log",
                columns: new[] { "entity_type", "entity_id" });

            migrationBuilder.CreateIndex(
                name: "ix_audit_log_user_id_created_at",
                table: "audit_log",
                columns: new[] { "user_id", "created_at" },
                descending: new[] { false, true });

            migrationBuilder.CreateIndex(
                name: "ix_automation_rules_default_cv_document_id",
                table: "automation_rules",
                column: "default_cv_document_id");

            migrationBuilder.CreateIndex(
                name: "ix_automation_rules_user_id_is_active",
                table: "automation_rules",
                columns: new[] { "user_id", "is_active" });

            migrationBuilder.CreateIndex(
                name: "ix_companies_domain",
                table: "companies",
                column: "domain");

            migrationBuilder.CreateIndex(
                name: "uq_companies_normalized_name",
                table: "companies",
                column: "normalized_name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_company_blocklist_company_id",
                table: "company_blocklist",
                column: "company_id");

            migrationBuilder.CreateIndex(
                name: "uq_connected_accounts_user_provider_account",
                table: "connected_accounts",
                columns: new[] { "user_id", "provider", "provider_account_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_contacts_company_id",
                table: "contacts",
                column: "company_id");

            migrationBuilder.CreateIndex(
                name: "uq_contacts_user_id_email",
                table: "contacts",
                columns: new[] { "user_id", "email" },
                unique: true,
                filter: "email IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "ix_documents_user_id_kind",
                table: "documents",
                columns: new[] { "user_id", "kind" },
                unique: true,
                filter: "is_default = 1 AND deleted_at IS NULL");

            migrationBuilder.CreateIndex(
                name: "ix_email_match_candidates_application_id",
                table: "email_match_candidates",
                column: "application_id");

            migrationBuilder.CreateIndex(
                name: "ix_email_messages_thread_id_received_at",
                table: "email_messages",
                columns: new[] { "thread_id", "received_at" });

            migrationBuilder.CreateIndex(
                name: "ix_email_messages_user_id_needs_review",
                table: "email_messages",
                column: "user_id",
                filter: "match_status IN ('ambiguous', 'unmatched')");

            migrationBuilder.CreateIndex(
                name: "ix_email_messages_user_id_received_at",
                table: "email_messages",
                columns: new[] { "user_id", "received_at" },
                descending: new[] { false, true });

            migrationBuilder.CreateIndex(
                name: "uq_email_messages_account_provider_message",
                table: "email_messages",
                columns: new[] { "connected_account_id", "provider_message_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_email_threads_application_id",
                table: "email_threads",
                column: "application_id");

            migrationBuilder.CreateIndex(
                name: "ix_email_threads_user_id",
                table: "email_threads",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "uq_email_threads_account_provider_thread",
                table: "email_threads",
                columns: new[] { "connected_account_id", "provider_thread_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "uq_form_run_steps_form_run_id_step_no",
                table: "form_run_steps",
                columns: new[] { "form_run_id", "step_no" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_form_runs_application_id_started_at",
                table: "form_runs",
                columns: new[] { "application_id", "started_at" },
                descending: new[] { false, true });

            migrationBuilder.CreateIndex(
                name: "ix_form_runs_status",
                table: "form_runs",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "ix_form_runs_template_id",
                table: "form_runs",
                column: "template_id");

            migrationBuilder.CreateIndex(
                name: "ix_form_runs_user_id",
                table: "form_runs",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "uq_form_templates_domain_version",
                table: "form_templates",
                columns: new[] { "domain", "version" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_import_jobs_connected_account_id",
                table: "import_jobs",
                column: "connected_account_id");

            migrationBuilder.CreateIndex(
                name: "ix_import_jobs_user_id_created_at",
                table: "import_jobs",
                columns: new[] { "user_id", "created_at" },
                descending: new[] { false, true });

            migrationBuilder.CreateIndex(
                name: "ix_interviews_application_id",
                table: "interviews",
                column: "application_id");

            migrationBuilder.CreateIndex(
                name: "ix_interviews_source_message_id",
                table: "interviews",
                column: "source_message_id");

            migrationBuilder.CreateIndex(
                name: "ix_interviews_user_id_scheduled_at_upcoming",
                table: "interviews",
                columns: new[] { "user_id", "scheduled_at" },
                filter: "status IN ('proposed', 'confirmed')");

            migrationBuilder.CreateIndex(
                name: "ix_job_postings_company_id",
                table: "job_postings",
                column: "company_id");

            migrationBuilder.CreateIndex(
                name: "ix_job_postings_deadline",
                table: "job_postings",
                column: "deadline");

            migrationBuilder.CreateIndex(
                name: "ix_job_postings_source_id",
                table: "job_postings",
                column: "source_id");

            migrationBuilder.CreateIndex(
                name: "ix_job_postings_user_id_state_match_score",
                table: "job_postings",
                columns: new[] { "user_id", "state", "match_score" },
                descending: new[] { false, false, true });

            migrationBuilder.CreateIndex(
                name: "uq_job_postings_user_id_dedupe_hash",
                table: "job_postings",
                columns: new[] { "user_id", "dedupe_hash" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_job_sources_is_enabled_last_run_at",
                table: "job_sources",
                columns: new[] { "is_enabled", "last_run_at" });

            migrationBuilder.CreateIndex(
                name: "ix_job_sources_user_id",
                table: "job_sources",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "uq_notification_channels_user_id_channel",
                table: "notification_channels",
                columns: new[] { "user_id", "channel" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_notification_deliveries_notification_id",
                table: "notification_deliveries",
                column: "notification_id");

            migrationBuilder.CreateIndex(
                name: "ix_notification_deliveries_status_next_attempt_at",
                table: "notification_deliveries",
                columns: new[] { "status", "next_attempt_at" });

            migrationBuilder.CreateIndex(
                name: "ix_notifications_application_id",
                table: "notifications",
                column: "application_id");

            migrationBuilder.CreateIndex(
                name: "ix_notifications_interview_id",
                table: "notifications",
                column: "interview_id");

            migrationBuilder.CreateIndex(
                name: "ix_notifications_message_id",
                table: "notifications",
                column: "message_id");

            migrationBuilder.CreateIndex(
                name: "ix_notifications_user_id_created_at",
                table: "notifications",
                columns: new[] { "user_id", "created_at" },
                descending: new[] { false, true });

            migrationBuilder.CreateIndex(
                name: "ix_notifications_user_id_unread",
                table: "notifications",
                column: "user_id",
                filter: "read_at IS NULL");

            migrationBuilder.CreateIndex(
                name: "uq_notifications_user_id_dedupe_key",
                table: "notifications",
                columns: new[] { "user_id", "dedupe_key" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_profile_education_user_id",
                table: "profile_education",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "ix_profile_experience_user_id",
                table: "profile_experience",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "ix_profile_projects_user_id",
                table: "profile_projects",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "ux_profile_skills_user_id_lower_name",
                table: "profile_skills",
                columns: new[] { "user_id", "name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_reminders_application_id",
                table: "reminders",
                column: "application_id");

            migrationBuilder.CreateIndex(
                name: "ix_reminders_due_at_pending",
                table: "reminders",
                column: "due_at",
                filter: "state = 'pending'");

            migrationBuilder.CreateIndex(
                name: "ix_reminders_interview_id",
                table: "reminders",
                column: "interview_id");

            migrationBuilder.CreateIndex(
                name: "ix_reminders_user_id",
                table: "reminders",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "ix_search_profiles_user_id_is_active",
                table: "search_profiles",
                columns: new[] { "user_id", "is_active" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "answer_bank");

            migrationBuilder.DropTable(
                name: "application_drafts");

            migrationBuilder.DropTable(
                name: "application_events");

            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "audit_log");

            migrationBuilder.DropTable(
                name: "company_blocklist");

            migrationBuilder.DropTable(
                name: "email_match_candidates");

            migrationBuilder.DropTable(
                name: "form_run_steps");

            migrationBuilder.DropTable(
                name: "import_jobs");

            migrationBuilder.DropTable(
                name: "notification_channels");

            migrationBuilder.DropTable(
                name: "notification_deliveries");

            migrationBuilder.DropTable(
                name: "notification_preferences");

            migrationBuilder.DropTable(
                name: "profile_education");

            migrationBuilder.DropTable(
                name: "profile_experience");

            migrationBuilder.DropTable(
                name: "profile_projects");

            migrationBuilder.DropTable(
                name: "profile_skills");

            migrationBuilder.DropTable(
                name: "profiles");

            migrationBuilder.DropTable(
                name: "reminders");

            migrationBuilder.DropTable(
                name: "search_profiles");

            migrationBuilder.DropTable(
                name: "usage_counters");

            migrationBuilder.DropTable(
                name: "user_settings");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "form_runs");

            migrationBuilder.DropTable(
                name: "notifications");

            migrationBuilder.DropTable(
                name: "form_templates");

            migrationBuilder.DropTable(
                name: "interviews");

            migrationBuilder.DropTable(
                name: "email_messages");

            migrationBuilder.DropTable(
                name: "email_threads");

            migrationBuilder.DropTable(
                name: "applications");

            migrationBuilder.DropTable(
                name: "connected_accounts");

            migrationBuilder.DropTable(
                name: "automation_rules");

            migrationBuilder.DropTable(
                name: "contacts");

            migrationBuilder.DropTable(
                name: "job_postings");

            migrationBuilder.DropTable(
                name: "documents");

            migrationBuilder.DropTable(
                name: "companies");

            migrationBuilder.DropTable(
                name: "job_sources");

            migrationBuilder.DropTable(
                name: "app_users");
        }
    }
}
