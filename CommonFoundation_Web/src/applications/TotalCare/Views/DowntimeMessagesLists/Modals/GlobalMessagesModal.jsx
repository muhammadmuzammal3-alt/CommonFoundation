import React, { useEffect, useState } from "react";
import { toast } from "react-toastify";
import { useTranslation } from "react-i18next";
import { Col, Container, Row, Button } from "reactstrap";
import { SCREEN_ELEMENT_TYPES } from "../../../../../system";
import { allSharedComponents, customToast } from "../../../../../shared";

//You can extract any shared component needed from here.
const { Protect, ReactTableWithoutPagination } = allSharedComponents;

let SelectedRows = [];

const GlobalMessagesModal = (props) => {
  //Used for translation of key words.
  const { t } = useTranslation("common");
  const { gridAllData, toggle, downtimeMessagesListsId } = props;

  const [isSelected, setIsSelected] = useState(true);
  const [uniqueValues, setUniqueValues] = useState([]);

  const tableConfiguration = {
    actionColumn: false,
    edit: false,
    delete: false,
    view: false,
    checkboxColumn: true,
    filter: true,
    stable: true,
  };

  const headers = [
    {
      id: "messageCode",
      Header: "downtime_message_lists_message_code",
      accessor: "messageCode",
    },
    {
      id: "message",
      Header: "downtime_message_lists_message",
      accessor: "message",
      filter: "configurationalData",
      Cell: ({ value }) => (value ? t(value) : ""),
    },
    {
      id: "globalCategory.description",
      Header: "downtime_message_lists_global_category",
      accessor: "globalCategory.description",
      filter:"configurationalData",
      Cell: ({ value }) => (value ? t(value) : ""),
    },
  ];

  const setSelectedRows = (data) => {
    if (isSelected) SelectedRows = data;
  };

  const resetModalData = () => {
    SelectedRows = [];
    setIsSelected(false);
  };

  const handleSubmit = () => {
    if (SelectedRows.length < 1) {
      customToast(t("select_global_message"), toast.TYPE.ERROR);
      return;
    }
    let dataToSend = {
      downtimeCategorySetupId: props.selectedNodeId,
      globalMessageIds: SelectedRows,
    };
    props.dataToSend(dataToSend, downtimeMessagesListsId);

    toggle(false);
    resetModalData();
  };

  useEffect(() => {
    setUniqueValues(gridAllData);
    //eslint-disable-next-line
  }, [gridAllData]);

  return (
    <Container>
      <Row>
        <Col>
          <div className="h-20rem scrollable">
            <ReactTableWithoutPagination
              nestedModal
              columns={[...headers]}
              data={[...uniqueValues]}
              tableConfiguration={tableConfiguration}
              setSelectedMachineRows={setSelectedRows}
            />
          </div>
          <hr />
          <Protect itemType={SCREEN_ELEMENT_TYPES.BUTTON} itemName="btn_submit">
            <Button
              type="submit"
              className="submit-button"
              color="success"
              onClick={() => {
                handleSubmit();
              }}
            >
              {t("submit")}
            </Button>
          </Protect>
        </Col>
      </Row>
    </Container>
  );
};

export default GlobalMessagesModal;
