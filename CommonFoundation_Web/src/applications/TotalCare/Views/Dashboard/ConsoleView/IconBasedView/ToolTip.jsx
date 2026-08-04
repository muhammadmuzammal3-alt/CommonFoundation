import React, { useState } from "react";
import { Tooltip } from "reactstrap";
import { useTranslation } from "react-i18next";

const ToolTip = (props) => {
  const { t } = useTranslation("common");

  const [targetId, setTargetId] = useState({});

  const toggle = (targetName) => {
    if (!targetId[targetName]) {
      setTargetId({
        ...targetId,
        [targetName]: { tooltipOpen: true },
      });
    } else {
      setTargetId({
        ...targetId,
        [targetName]: { tooltipOpen: !targetId[targetName].tooltipOpen },
      });
    }
  };

  const isToolTipOpen = (targetName) => {
    return targetId[targetName] ? targetId[targetName].tooltipOpen : false;
  };

  return (
    <div>
      <Tooltip
        dir={"ltr"}
        trigger="hover"
        placement="right"
        target={props.id}
        toggle={() => toggle(props.id)}
        isOpen={isToolTipOpen(props.id)}
        popperClassName="tooltip_opacity"
        modifiers={{ preventOverflow: { boundariesElement: "viewport" } }}
      >
        <table className="table tooltip_table">
          <tbody>
            <tr>
              <th>{t("description")}</th>
              <td>{props.servicePoint.description}</td>
            </tr>
            <tr>
              <th>{t("sp_code")}</th>
              <td>{props.servicePoint.code}</td>
            </tr>
            <tr>
              <th>{t("last_open_message")}</th>
              <td>{props.servicePoint.lastOpenGlobalMessageDescription}</td>
            </tr>
            <tr>
              <th>{t("pending_message")}</th>
              <td>{props.servicePoint.noOfPendingMessages}</td>
            </tr>
          </tbody>
        </table>
      </Tooltip>
    </div>
  );
};

export default ToolTip;
