import React from "react";
import { useTranslation } from "react-i18next";
import { Row, Container, Col } from "reactstrap";
import { allSharedComponents } from "../../../../../../shared";

//You can extract any shared component needed from here.
const { ReactTableWithoutPagination } = allSharedComponents;

const AllMessagesTab = (props) => {
  //Used for translation of key words.
  const { t } = useTranslation("common");

  const TableConfiguration = {
    actionColumn: false,
    edit: false,
    delete: false,
    view: false,
    checkboxColumn: false,
  };

  const headers = [
    {
      id: "globalMessageCode",
      Header: t("message_code"),
      accessor: "globalMessageCode",
    },
    {
      id: "messageReceived.requestBody",
      Header: t("message_description"),
      accessor: "messageReceived.requestBody",
    },
    {
      id: "messageComment",
      Header: t("message_comment"),
      accessor: "messageComment",
      Cell: ({ value }) => (value ? t("yes") : t("no")),
    },
    {
      id: "messageReceivedId",
      Header: t("message_id"),
      accessor: "messageReceivedId",
    },
    {
      id: "severity.name",
      Header: t("message_severity"),
      accessor: "severity.name",
      Cell: (props) => {
        const style = {
          paddingLeft: "20px",
          fontSize: "17px",
        };
        return props.cell.value === "Info" ? (
          <span style={style}>
            <i className="text-success fa fa-info-circle" />
          </span>
        ) : props.cell.value === "Error" ? (
          <span style={style}>
            <i className="text-danger fas fa-times-circle" />
          </span>
        ) : props.cell.value === "Warning" ? (
          <span style={style}>
            <i className="text-warning fa fa-exclamation-triangle" />
          </span>
        ) : null;
      },
    },

    {
      id: "servicePoints.name",
      Header: t("sp_name"),
      accessor: "servicePoints.name",
    },
    {
      id: "servicePoints.code",
      Header: t("sp_code"),
      accessor: "servicePoints.code",
    },
    {
      id: "servicePoints.servicePointGroup.name",
      Header: t("sp_group"),
      accessor: "servicePoints.servicePointGroup.name",
    },
    {
      id: "location.name",
      Header: t("location"),
      accessor: "location.name",
    },
    {
      id: "eventStarted",
      Header: t("event_started"),
      accessor: "eventStarted",
    },
    {
      id: "eventStopped",
      Header: t("event_stopped"),
      accessor: "eventStopped",
    },
    {
      id: "additionalData",
      Header: t("additional_data"),
      accessor: "additionalData",
    },
  ];

  return (
    <Container>
      <Row>
        <Col>
          <ReactTableWithoutPagination
            columns={[...headers]}
            data={[]}
            tableConfiguration={TableConfiguration}
            itemName=""
          />
        </Col>
      </Row>
    </Container>
  );
};

export default AllMessagesTab;
