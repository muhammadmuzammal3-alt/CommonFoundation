export const GLOBAL_STATUS = {
  SUCCESS: 0,
  ERROR: 1,
  UNAUTHORIZED: 2,
};

export const EXPORT_OPTIONS = {
  GRID_DATA: 0,
  ALL_DATA: 1,
  SELECTED_ROWS: 2,
};

export const EXPORT_TYPES = {
  EXCEL: 0,
  PDF: 1,
  CSV: 2,
};

export const GLOBAL_TABLE_ACTIONS = {
  EDIT: 0,
  DELETE: 1,
  VIEW: 2,
  DUPLICATE: 3,
  SCREEN_ACTIONS: 4,
  MULTI_EDIT: 5,
  GRID_ADD: 6,
  BULK_ADD: 7,
  PREVIEW: 8,
  DOWNLOAD: 9,
  CONTACT_DELETE: 10,
};

export const GENERIC_CRUD = {
  CREATE: "_CREATE",
  RETRIEVE: "_RETRIEVE",
  UPDATE: "_UPDATE",
  DELETE: "_DELETE",
  RESET: "_RESET",
  RETRIEVE_All: "_RETRIEVE_All",
  FILTER: "_FILTER",
  EXPORT_ALL: "EXPORT_ALL",
};

export const SCREEN_PRIVILIDGES = {
  ADMIN: 1,
  CUSTOM: 2,
  NONE: 0,
};

export const SCREEN_ELEMENT_PRIVILIGES = {
  READ_ONLY: 1,
  FULL_CONTROL: 2,
  NO_ACCESS: 0,
};

export const SCREEN_ELEMENT_TYPES = {
  BUTTON: 0,
  FIELD: 1,
  TABLE: 2,
};

export const MESSAGE_SEVERITY = {
  INFO: 1,
  WARNING: 2,
  ERROR: 3,
};

export const MESSAGE_TYPE = {
  SYSTEM: 1,
  APPLICATION: 2,
  USER: 3,
};

export const OPERATIONAL_STATUS = {
  ALL_FINE: 1,
  OUT_OF_ORDER: 2,
  ERRORS: 3,
  ATTENTION: 4,
  UNKNOWN: -1,
};

export const VIEW_TYPE = {
  CONDENSED: 1,
  DETAILED: 2,
  ICON: 3,
  GOOGLE: 4,
};

export const APPLICATION = {
  COMMON_FOUNDATION: 1,
  TOTAL_CARE: 3,
  TRANSACTION_SERVER: 2,
  REPORTS_MANAGER: 4,
};

export const APPLICATIONS = [
  { id: 1, name: "common_foundation" },
  { id: 2, name: "transaction_server" },
  { id: 3, name: "total_care" },
  // { id: 4, name: "reports_manager" }
];

export const COUNTRIES = [
  { id: 1, name: "greek", label: "Greece" },
  { id: 2, name: "italian", label: "Italy" },
  { id: 3, name: "spain", label: "Spain" },
];

export const SCREENS_IDS = {
  USERS_SCREEN_ID: 2,
  ROLES_SCREEN_ID: 3,
  POLICIES_SCREEN_ID: 4,
  USER_GROUPS_SCREEN_ID: 5,
  ORGANIZATIONS_SCREEN_ID: 6,
  PERIPHERALS_SCREEN_ID: 7,
  PERIPHERALS_TYPES_SCREEN_ID: 8,
  MACHINE_FAMILES_SCREEN_ID: 9,
  MACHINE_MODELS_SCREEN_ID: 10,
  MACHINES_SCREEN_ID: 11,
  HOLIDAY_PROFILES_SCREEN_ID: 12,
  WORKING_SCHEDULES_SCREEN_ID: 13,
  ORGANIZATION_TYPES_SCREEN_ID: 14,
  USER_TYPES_SCREEN_ID: 15,
  AUDIT_SCREEN_ID: 16,
  MACHINE_CONFIGURATION_SCREEN_ID: 17,
  SERVICE_GROUPS_SCREEN_ID: 19,
  LOCATIONS_SCREEN_ID: 18,
  SERVICE_POINTS_SCREEN_ID: 20,
  SUSPECT_TRANSACTION_SCREEN_ID: 21,
  DETAILED_TRANSACTIONS_SCREEN_ID: 22,
  CONSOLES_SCREEN_ID: 23,
  ALL_MESSAGES_SCREEN_ID: 24,
  GLOBAL_MESSAGES_SCREEN_ID: 25,
  GLOBAL_MESSAGES_CATOGRIES_SCREEN_ID: 26,
  CATALOGUE_CONFIGURATION_SCREEN_ID: 27,
  CATALOGUE_MESSAGE_CONFIGURATION_SCREEN_ID: 28,
  TC_SERVICE_POINTS_SCREEN_ID: 29,
  TC_DASHBOARD_SCREEN_ID: 30,
  SERVICES_AND_RULES_SCREEN_ID: 31,
  UPLOAD_REPORT_SCREEN_ID: 32,
  TRANSLATION_SCREEN_ID: 33,
  DAILY_TRANSACTIONS_SCREEN_ID: 34,
  DAILY_CARD_PAYMENT_TRANSACTIONS_SCREEN_ID: 35,
  DAILY_REQUESTED_TRANSACTIONS_SCREEN_ID: 36,
  DAILY_DISPENSED_PIECES_PER_DENOMINATION_SCREEN_ID: 37,
  DOWNTIME_MESSAGES_LISTS_SCREEN_ID: 38,
  SP_UPTIME_BASIC_SCREEN_ID: 39,
  SERVICE_AVAILABILITY_ID: 40,
  SERVICE_POINT_AVAILABILITY_ID: 41,
  CONTACTS_SCREEN_ID: 42,
  ALERT_TEMPLATES_SCREEN_ID: 43,
  ALERTS_SETUP_SCREEN_ID: 44,
  ALERTS_HISTORY_SCREEN_ID: 45,
  VENDORS_SCREEN_ID: 46,
};

export const SERVER_TRANSLATION_KEYS = [
  "invalid_input",
  "update_success",
  "delete_success",
  "insert_success",
  "object_not_exists",
  "user_login_failed",
  "user_registration_failed",
  "invalid_login",
  "user_updation_failed",
  "not_active",
  "not_allowed",
  "something_went_wrong",
  "email_sent_success",
  "email_sent_failure",
  "username_incorrect",
  "password_incorrect",
  "user_not_active",
  "email_not_verified",
  "invalid_token",
  "user_already_exists",
  "unknown_failure",
  "email_is_taken",
  "email_is_invalid",
  "lockout_not_enabled",
  "optimistic_concurrency_failure",
  "password_too_short",
  "password_must_have_digit",
  "password_must_have_lowercase",
  "password_must_have_non_alphanumeric",
  "password_must_have_uppercase",
  "role_name_taken",
  "role_name_invalid",
  "user_has_a_password_set",
  "user_already_in_role",
  "user_not_in_role",
  "email_not_found",
  "password_reset_sent",
  "with_same_name_exists",
  "inactive_with_same_name_exists",
  "related_entity",
  "Network Error",
  "unable_to_access_server",
  "sub_nodes_level_up",
  "msgs_will_be_shifted",
  "duplicate_value_exist",
  "default_template_not_deleted",
  "alert_template_not_deleted",
  "vendor_not_deleted",
  "vendor_not_updated",
];
