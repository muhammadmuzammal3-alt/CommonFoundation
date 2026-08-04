import React, { useState } from "react";
import { useTranslation } from "react-i18next";
import classnames123 from "classnames";
import {
  Row,
  Container,
  Col,
  TabContent,
  TabPane,
  Nav,
  NavItem,
  NavLink,
} from "reactstrap";
import { OPERATIONAL_STATUS } from "../../../../../system";
import { allSharedComponents } from "../../../../../shared";
import AllMessagesTab from "./Tabs/AllMessagesTab";
import DetailOfServicePointsTab from "./Tabs/DetailOfServicePointsTab";

//You can extract any shared component needed from here.
const { ReactTableWithoutPagination } = allSharedComponents;

const ServicePointsInfoModal = (props) => {
  //Used for translation of key words.
  const { t } = useTranslation("common");

  const [activeTab, setActiveTab] = useState("pendingMessageTab");
  const toggle = (tab) => {
    if (activeTab !== tab) setActiveTab(tab);
  };

  const TableConfiguration = {
    actionColumn: false,
    edit: false,
    delete: false,
    view: false,
    checkboxColumn: false,
  };

  const headers = [
    {
      id: "operationalStatusId",
      Header: t("operational_status"),
      accessor: "operationalStatusId",
      Cell: (props) => {
        return props.cell.value === OPERATIONAL_STATUS.ALL_FINE
          ? t("all_fine")
          : props.cell.value === OPERATIONAL_STATUS.ATTENTION
            ? t("working_needs_attention")
            : props.cell.value === OPERATIONAL_STATUS.ERRORS
              ? t("working_with_errors")
              : props.cell.value === OPERATIONAL_STATUS.OUT_OF_ORDER
                ? t("out_of_order")
                : "";
      },
    },
    {
      id: "noOfPendingMessages",
      Header: t("pending_messages"),
      accessor: "noOfPendingMessages",
    },
  ];

  return (
    <Container>
      <Row>
        <Col>
          <Nav tabs className="mb-2">
            <NavItem className="cursor_pointer">
              <NavLink
                className={classnames123({
                  active: activeTab === "pendingMessageTab",
                })}
                onClick={() => {
                  toggle("pendingMessageTab");
                }}
              >
                {t("pending_messages")}
              </NavLink>
            </NavItem>
            <NavItem className="cursor_pointer">
              <NavLink
                className={classnames123({
                  active: activeTab === "allMessagesTab",
                })}
                onClick={() => {
                  toggle("allMessagesTab");
                }}
              >
                {t("all_messages")}
              </NavLink>
            </NavItem>
            <NavItem className="cursor_pointer">
              <NavLink
                className={classnames123({
                  active: activeTab === "detailOfServicePointsTab",
                })}
                onClick={() => {
                  toggle("detailOfServicePointsTab");
                }}
              >
                {t("detail_of_service_points")}
              </NavLink>
            </NavItem>
          </Nav>
          <TabContent activeTab={activeTab}>
            <TabPane tabId="pendingMessageTab">
              <div className="form-height scrollable">
                <Container>
                  <Row>
                    <Col>
                      <ReactTableWithoutPagination
                        columns={[...headers]}
                        data={[props.model]}
                        tableConfiguration={TableConfiguration}
                        itemName=""
                      />
                    </Col>
                  </Row>
                </Container>
              </div>
            </TabPane>
            <TabPane tabId="allMessagesTab">
              <div className="form-height scrollable">
                <AllMessagesTab {...props} />
              </div>
            </TabPane>
            <TabPane tabId="detailOfServicePointsTab">
              <div className="form-height scrollable">
                <DetailOfServicePointsTab  {...props} />
              </div>
            </TabPane>
          </TabContent>
        </Col>
      </Row>
    </Container>
  );
};

export default ServicePointsInfoModal;
