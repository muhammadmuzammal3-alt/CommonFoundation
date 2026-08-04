import { MESSAGE_SEVERITY, MESSAGE_TYPE } from "../system";

export const severity = [
  { id: MESSAGE_SEVERITY.INFO, name: "Info" },
  { id: MESSAGE_SEVERITY.WARNING, name: "Warning" },
  { id: MESSAGE_SEVERITY.ERROR, name: "Error" },
];

export const message_type = [
  { id: MESSAGE_TYPE.SYSTEM, name: "System Messages" },
  {
    id: MESSAGE_TYPE.APPLICATION,
    name: "Application Messages",
  },
  { id: MESSAGE_TYPE.USER, name: "User Messages" },
];